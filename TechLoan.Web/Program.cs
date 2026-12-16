using Microsoft.AspNetCore.Authentication.Cookies;
using TechLoan.Web.Middleware;
using TechLoan.Web.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<TokenHandler>();
builder.Services.AddHttpClient("TechLoanApi", cliente =>
{
    cliente.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]!);
}).AddHttpMessageHandler<TokenHandler>();
builder.Services.AddScoped<AuthApiCliente>();
builder.Services.AddScoped<UsuariosApiCliente>();
builder.Services.AddScoped<CuentaApiCliente>();
builder.Services.AddScoped<CatalogoApiCliente>();
builder.Services.AddScoped<ModelosApiCliente>();
builder.Services.AddScoped<SolicitudesApiCliente>();
builder.Services.AddScoped<PrestamosApiCliente>();
builder.Services.AddScoped<EquiposApiCliente>();
builder.Services.AddScoped<RevisionApiCliente>();
builder.Services.AddScoped<EntregasApiCliente>();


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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseMiddleware<CambioContrasenaObligatorioMiddleware>();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
