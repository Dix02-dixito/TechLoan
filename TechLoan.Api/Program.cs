 using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using TechLoan.Api.Datos.Implementaciones;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Middleware;
using TechLoan.Api.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICuentaDatos, CuentaDatos>();
builder.Services.AddScoped<IUsuarioDatos, UsuarioDatos>();
builder.Services.AddScoped<ICategoriaDatos, CategoriaDatos>();
builder.Services.AddScoped<IModeloDatos, ModeloDatos>();
builder.Services.AddScoped<ICatalogoDatos, CatalogoDatos>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ICodigoServicio, CodigoServicio>();
builder.Services.AddScoped<ICorreoServicio, CorreoServicio>();
builder.Services.AddScoped<ISolicitudDatos, SolicitudDatos>();
builder.Services.AddScoped<IPrestamoDatos, PrestamoDatos>();

builder.Services.AddScoped<IDashboardUsuarioDatos, DashboardUsuarioDatos>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            RoleClaimType = ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<ManejoErroresMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();