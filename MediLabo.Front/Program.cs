
using MediLabo.Front.Authentication;
using MediLabo.Front.Clients;
using MediLabo.Front.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

var gatewayUrl = builder.Configuration["GatewayUrl"]
    ?? throw new InvalidOperationException("Adresse de la gateway 'GatewayUrl' introuvable.");

var gatewayUri = new Uri(gatewayUrl);

// Add services to the container.
builder.Services.AddRazorComponents();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/connexion";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

builder.Services.AddAuthorization();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<AjoutAuthorizationHandler>();

builder.Services.AddHttpClient<PatientsClient>(client =>
    client.BaseAddress = gatewayUri)
    .AddHttpMessageHandler<AjoutAuthorizationHandler>();

builder.Services.AddHttpClient<NotesClient>(client =>
    client.BaseAddress = gatewayUri)
    .AddHttpMessageHandler<AjoutAuthorizationHandler>();

builder.Services.AddHttpClient<RisqueClient>(client =>
    client.BaseAddress = gatewayUri)
    .AddHttpMessageHandler<AjoutAuthorizationHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .RequireAuthorization();

app.MapPost("/deconnexion", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync();
    return Results.Redirect("/connexion");
})
    .RequireAuthorization();

app.Run();
