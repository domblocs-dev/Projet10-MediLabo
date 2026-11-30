using MediLabo.Patients.Authentication;
using MediLabo.Patients.Data;
using MediLabo.Patients.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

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

builder.Services.AddDbContext<UtilisateursDbContext>(options =>
    options.UseInMemoryDatabase("Utilisateurs"));

builder.Services.AddIdentityCore<IdentityUser>()
    .AddEntityFrameworkStores<UtilisateursDbContext>();

builder.Services.AddAuthentication(BasicAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(BasicAuthenticationHandler.SchemeName, null);

var app = builder.Build();

await UtilisateursSeed.SeedAsync(app.Services, app.Configuration);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers()
    .RequireAuthorization();

app.Run();
