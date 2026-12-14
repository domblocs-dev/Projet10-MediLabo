using MediLabo.Authentification;
using MediLabo.Risque.Clients;

var builder = WebApplication.CreateBuilder(args);

var patientsUrl = builder.Configuration["PatientsUrl"]
    ?? throw new InvalidOperationException("Adresse du service Patients 'PatientsUrl' introuvable.");
var notesUrl = builder.Configuration["NotesUrl"]
    ?? throw new InvalidOperationException("Adresse du service Notes 'NotesUrl' introuvable.");

var patientsUri = new Uri(patientsUrl);
var notesUri = new Uri(notesUrl);

// Add services to the container.

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<RelaiAuthorizationHandler>();
builder.Services.AddHttpClient("Patients", client => client.BaseAddress = patientsUri)
    .AddHttpMessageHandler<RelaiAuthorizationHandler>();
builder.Services.AddHttpClient("Notes", client => client.BaseAddress = notesUri)
    .AddHttpMessageHandler<RelaiAuthorizationHandler>();
builder.Services.AddScoped<DossierClient>();
builder.Services.AddAuthentificationBasic();

builder.Services.AddProblemDetails();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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