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
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Pega solo el token (sin la palabra Bearer)."
    });
    opciones.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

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
builder.Services.AddScoped<IEquipoDatos, EquipoDatos>();
builder.Services.AddScoped<IRevisionSolicitudDatos, RevisionSolicitudDatos>();
builder.Services.AddScoped<IEntregaDatos, EntregaDatos>();

builder.Services.AddScoped<IDashboardUsuarioDatos, DashboardUsuarioDatos>();
builder.Services.AddScoped<IDashboardGestionDatos, DashboardGestionDatos>(); 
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