using DriveNow.Components;
using DriveNow.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/login");
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthenticationStateProvider>(services =>
    services.GetRequiredService<AuthService>());
builder.Services.AddScoped<AppStateService>();

var allowUntrustedCourseApi = (HttpClientHandler handler) =>
{
    if (builder.Environment.IsDevelopment())
    {
        handler.ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    }
};

builder.Services.AddHttpClient<CarService>(client =>
    client.BaseAddress = new Uri("https://egolance.com/api/cars/"))
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var handler = new HttpClientHandler();
        allowUntrustedCourseApi(handler);
        return handler;
    });

builder.Services.AddHttpClient<BookingService>(client =>
    client.BaseAddress = new Uri("https://egolance.com/api/bookings/"))
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var handler = new HttpClientHandler();
        allowUntrustedCourseApi(handler);
        return handler;
    });

builder.Services.AddHttpClient<LocationService>(client =>
    client.BaseAddress = new Uri("https://egolance.com/api/locations/"))
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var handler = new HttpClientHandler();
        allowUntrustedCourseApi(handler);
        return handler;
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
