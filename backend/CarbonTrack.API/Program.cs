using CarbonTrack.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// CARBONTRACK API
// Configuração dos serviços
// ============================================

builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexão com o banco de dados MySQL
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string não configurada.");

// Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
{
  options.UseMySQL(connectionString);
});

// CORS - comunicação com Angular local
builder.Services.AddCors(options =>
{
  options.AddPolicy("CarbonTrackFrontend", policy =>
  {
    policy
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod();
  });
});

var app = builder.Build();

// ============================================
// Pipeline HTTP
// ============================================

app.UseSwagger();

app.UseSwaggerUI(options =>
{
  options.DocumentTitle = "CarbonTrack API";

  options.SwaggerEndpoint(
      "/swagger/v1/swagger.json",
      "CarbonTrack API v1"
  );
});

app.UseHttpsRedirection();

app.UseCors("CarbonTrackFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
