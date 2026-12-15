using CarbonTrack.API.Data;
using CarbonTrack.API.Enums;
using CarbonTrack.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarbonTrack.API.Services;

public static class AdminSeeder
{
  public static async Task InicializarAsync(
      IServiceProvider services)
  {
    using var scope = services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var configuration = scope.ServiceProvider
        .GetRequiredService<IConfiguration>();

    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<Usuario>>();

    var email = configuration["Admin:Email"]
        ?.Trim().ToLowerInvariant();

    var senha = configuration["Admin:Password"];

    if (string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(senha))
    {
      return;
    }

    if (senha.Length < 12)
    {
      throw new InvalidOperationException(
          "A senha administrativa deve possuir pelo menos 12 caracteres.");
    }

    var usuarioExistente = await context.Usuarios
        .FirstOrDefaultAsync(u => u.Email == email);

    if (usuarioExistente is not null)
    {
      if (usuarioExistente.Perfil !=
          PerfilUsuario.Administrador)
      {
        throw new InvalidOperationException(
            "O e-mail administrativo já pertence a outro perfil.");
      }

      return;
    }

    var admin = new Usuario
    {
      Nome = "Administrador CarbonTrack",
      Email = email,
      Perfil = PerfilUsuario.Administrador,
      Ativo = true,
      CriadoEm = DateTime.UtcNow
    };

    admin.SenhaHash = passwordHasher.HashPassword(
        admin,
        senha
    );

    context.Usuarios.Add(admin);

    await context.SaveChangesAsync();
  }
}
