using MediLabo.Authentification;
using MediLabo.Patients.Data;
using MediLabo.Patients.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddProblemDetails();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("PatientsDb")
    ?? throw new InvalidOperationException("Chaîne de connexion 'PatientsDb' introuvable.");

builder.Services.AddDbContext<PatientsDbContext>(options =>
    options.UseSqlServer(connectionString)
        .UseSeeding(PatientsSeed.Seed)
        .UseAsyncSeeding(PatientsSeed.SeedAsync));

builder.Services.AddScoped<PatientRepository>();

builder.Services.AddAuthentificationBasic();

var app = builder.Build();

await UtilisateursSeed.SeedAsync(app.Services, app.Configuration);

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
