using MediLabo.Authentification;
using MediLabo.Notes.Data;
using MediLabo.Notes.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddProblemDetails();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("NotesDb")
    ?? throw new InvalidOperationException("Chaîne de connexion 'NotesDb' introuvable.");

builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseMongoDB(connectionString));

builder.Services.AddScoped<NoteRepository>();

builder.Services.AddAuthentificationBasic();

var app = builder.Build();

await UtilisateursSeed.SeedAsync(app.Services, app.Configuration);

// MongoDB n'a pas de migrations : on crée ici la collection et l'index sur patId.
// Le fournisseur MongoDB n'appelle pas UseSeeding : les notes de test sont ajoutées ici.
using (IServiceScope scope = app.Services.CreateScope())
{
    NotesDbContext db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    await db.Database.EnsureCreatedAsync();
    await NotesSeed.SeedAsync(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Avant l'authentification, pour donner aussi un corps au 401.
app.UseStatusCodePages();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers()
    .RequireAuthorization();

app.Run();
