using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using CarbonTrack.API.Data;
using CarbonTrack.API.Models;
using CarbonTrack.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// CONTROLLERS
// ============================================

builder.Services.AddControllers();

// ============================================
// BANCO DE DADOS MYSQL
// ============================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string não configurada.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
  options.UseMySQL(connectionString);
});

// ============================================
// SERVIÇOS DE AUTENTICAÇÃO
// ============================================

builder.Services.AddScoped<
    IPasswordHasher<Usuario>,
    PasswordHasher<Usuario>>();

builder.Services.AddScoped<TokenService>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Chave JWT não configurada.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "Emissor JWT não configurado.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "Destinatário JWT não configurado.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
      options.TokenValidationParameters =
          new TokenValidationParameters
          {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(jwtKey)),

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name,

            ClockSkew = TimeSpan.FromSeconds(30)
          };

      options.Events = new JwtBearerEvents
      {
        OnTokenValidated = async context =>
        {
          var id = context.Principal?.FindFirstValue(
              ClaimTypes.NameIdentifier);

          if (!int.TryParse(id, out var usuarioId))
          {
            context.Fail("Usuário inválido.");
            return;
          }

          var db = context.HttpContext.RequestServices
              .GetRequiredService<AppDbContext>();

          var usuario = await db.Usuarios
              .AsNoTracking()
              .FirstOrDefaultAsync(u =>
                  u.Id == usuarioId && u.Ativo);

          var perfil = context.Principal?
              .FindFirstValue(ClaimTypes.Role);

          if (usuario is null ||
              usuario.Perfil.ToString() != perfil)
          {
            context.Fail("Acesso não autorizado.");
          }
        }
      };
    });

builder.Services.AddAuthorization();

// ============================================
// LIMITAÇÃO DE REQUISIÇÕES
// ============================================

builder.Services.AddRateLimiter(options =>
{
  options.RejectionStatusCode = 429;

  options.GlobalLimiter =
      PartitionedRateLimiter.Create<HttpContext, string>(
          context =>
          {
            var ip = context.Connection.RemoteIpAddress
                  ?.ToString() ?? "unknown";

            var path = context.Request.Path;

            if (HttpMethods.IsPost(context.Request.Method) &&
                  path.StartsWithSegments("/api/auth"))
            {
              return RateLimitPartition
                    .GetFixedWindowLimiter(ip, _ =>
                        new FixedWindowRateLimiterOptions
                          {
                            PermitLimit = 20,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                            AutoReplenishment = true
                          });
            }

            return RateLimitPartition.GetNoLimiter(ip);
          });
});

// ============================================
// SWAGGER COM AUTENTICAÇÃO JWT
// ============================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
  options.SwaggerDoc("v1", new OpenApiInfo
  {
    Title = "CarbonTrack API",
    Version = "v1",
    Description =
          "API de gestão de propriedades e projetos ambientais."
  });

  options.AddSecurityDefinition(
      "Bearer",
      new OpenApiSecurityScheme
      {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,

        Description =
              "Informe apenas o token JWT retornado pelo login."
      });

  options.AddSecurityRequirement(document =>
      new OpenApiSecurityRequirement
      {
        [new OpenApiSecuritySchemeReference(
              "Bearer", document)] = []
      });
});

// ============================================
// CORS
// ============================================

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
{
  options.AddPolicy("CarbonTrackFrontend", policy =>
  {
    policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod();
  });
});

var app = builder.Build();

// ============================================
// PIPELINE HTTP
// ============================================

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment() ||
    app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
  app.UseSwagger();

  app.UseSwaggerUI(options =>
  {
    options.DocumentTitle = "CarbonTrack API";

    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "CarbonTrack API v1");
  });
}

app.UseRouting();

app.UseCors("CarbonTrackFrontend");

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// ============================================
// ADMINISTRADOR INICIAL
// ============================================

await AdminSeeder.InicializarAsync(app.Services);

app.Run();
