using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;
using TechLoan.Api.Datos.Implementaciones;
using TechLoan.Api.Datos.Interfaces;
using TechLoan.Api.Middleware;
using TechLoan.Api.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(opciones =>
{
    opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "pega solo el token sin la palabra bearer"
    });

    opciones.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// cuentas y usuarios
builder.Services.AddScoped<ICuentaDatos, CuentaDatos>();
builder.Services.AddScoped<IUsuarioDatos, UsuarioDatos>();

// catalogo y modelos
builder.Services.AddScoped<ICategoriaDatos, CategoriaDatos>();
builder.Services.AddScoped<IModeloDatos, ModeloDatos>();
builder.Services.AddScoped<ICatalogoDatos, CatalogoDatos>();

// servicios
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ICodigoServicio, CodigoServicio>();
builder.Services.AddScoped<ICorreoServicio, CorreoServicio>();

// solicitudes prestamos y entregas
builder.Services.AddScoped<ISolicitudDatos, SolicitudDatos>();
builder.Services.AddScoped<IPrestamoDatos, PrestamoDatos>();
builder.Services.AddScoped<IEquipoDatos, EquipoDatos>();
builder.Services.AddScoped<IRevisionSolicitudDatos, RevisionSolicitudDatos>();
builder.Services.AddScoped<IEntregaDatos, EntregaDatos>();

// devoluciones incidencias y sanciones
builder.Services.AddScoped<IDevolucionDatos, DevolucionDatos>();
builder.Services.AddScoped<IIncidenciaDatos, IncidenciaDatos>();
builder.Services.AddScoped<ISancionDatos, SancionDatos>();

// dashboard
builder.Services.AddScoped<IDashboardUsuarioDatos, DashboardUsuarioDatos>();
builder.Services.AddScoped<IDashboardGestionDatos, DashboardGestionDatos>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            RoleClaimType = ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<ManejoErroresMiddleware>();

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