using Microsoft.AspNetCore.Authentication.Cookies;
using TechLoan.Web.Middleware;
using TechLoan.Web.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<TokenHandler>();

builder.Services.AddHttpClient("TechLoanApi", cliente =>
{
    cliente.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]!);
}).AddHttpMessageHandler<TokenHandler>();

// cuentas y usuarios
builder.Services.AddScoped<AuthApiCliente>();
builder.Services.AddScoped<UsuariosApiCliente>();
builder.Services.AddScoped<CuentaApiCliente>();

// catalogo y modelos
builder.Services.AddScoped<CatalogoApiCliente>();
builder.Services.AddScoped<ModelosApiCliente>();

// solicitudes prestamos y entregas
builder.Services.AddScoped<SolicitudesApiCliente>();
builder.Services.AddScoped<PrestamosApiCliente>();
builder.Services.AddScoped<EquiposApiCliente>();
builder.Services.AddScoped<RevisionApiCliente>();
builder.Services.AddScoped<EntregasApiCliente>();

// devoluciones incidencias y sanciones
builder.Services.AddScoped<DevolucionesApiCliente>();
builder.Services.AddScoped<IncidenciasApiCliente>();
builder.Services.AddScoped<SancionesApiCliente>();

// dashboard
builder.Services.AddScoped<DashboardApiCliente>();
builder.Services.AddScoped<DashboardGestionApiCliente>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/Cuenta/Login";
        opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseMiddleware<CambioContrasenaObligatorioMiddleware>();

app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();