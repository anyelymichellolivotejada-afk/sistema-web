using HLsalonWeb.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<Conexion>();

builder.Services.AddScoped<UsuarioData>();
builder.Services.AddScoped<CitaData>();
builder.Services.AddScoped<ClienteData>();
builder.Services.AddScoped<ServicioData>();
builder.Services.AddScoped<FacturaData>();
builder.Services.AddScoped<ReporteData>();
builder.Services.AddScoped<DashboardData>();

QuestPDF.Settings.License =
    QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Asignar contraseñas iniciales
using (var scope = app.Services.CreateScope())
{
    var datos = scope.ServiceProvider
        .GetRequiredService<UsuarioData>();

    datos.ActualizarContrasenaWeb(1, "admin1234");
    datos.ActualizarContrasenaWeb(4, "1234");
    datos.ActualizarContrasenaWeb(5, "1234");
    datos.ActualizarContrasenaWeb(7, "1234");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();