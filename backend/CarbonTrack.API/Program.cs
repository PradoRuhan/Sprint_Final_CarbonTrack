
var builder = WebApplication.CreateBuilder(args);

// ============================================
// CARBONTRACK API
// Configuração dos serviços
// ============================================

// Controllers da aplicação
builder.Services.AddControllers();

// Documentação e testes da API com Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Construção da aplicação
var app = builder.Build();

// ============================================
// Configuração do pipeline HTTP
// ============================================

// Swagger disponível para avaliação da Sprint
app.UseSwagger();

app.UseSwaggerUI(options =>
{
  options.DocumentTitle = "CarbonTrack API";

  options.SwaggerEndpoint(
      "/swagger/v1/swagger.json",
      "CarbonTrack API v1"
  );
});

// Redirecionamento para HTTPS
app.UseHttpsRedirection();

// Autorização
app.UseAuthorization();

// Mapeamento dos Controllers
app.MapControllers();

// Inicialização da aplicação
app.Run();
