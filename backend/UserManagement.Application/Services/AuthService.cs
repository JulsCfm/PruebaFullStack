
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using UserManagement.Application.DTOs;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim();

        // 1. Buscar usuario por correo.
        var user = await _userRepository.GetByEmailAsync(email);

        if (user == null)
        {
            throw new UnauthorizedAccessException(
                "Correo o contraseña incorrectos.");
        }

        // 2. Comprobar si está eliminado o inactivo.
        if (!user.IsActive || user.DeletedAt != null)
        {
            throw new UnauthorizedAccessException(
                "La cuenta está inactiva.");
        }

        // 3. Verificar contraseña.
        var passwordResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.Password
        );

        if (passwordResult == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException(
                "Correo o contraseña incorrectos.");
        }

        // 4. Obtener configuración JWT.
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "No se encontró la clave JWT.");

        var keyBytes = Convert.FromBase64String(jwtKey);

        var signingKey = new SymmetricSecurityKey(keyBytes);

        // 5. Crear claims del usuario.
        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.UserId.ToString()),

            new Claim(
                ClaimTypes.Email,
                user.Email),

            new Claim(
                "role_id",
                user.RoleId.ToString())
        };

        // 6. Crear credenciales.
        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256
        );

        // 7. Crear token.
        var token = new JwtSecurityToken(
            issuer: "UserManagementAPI",
            audience: "UserManagementClient",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        // 8. Devolver token serializado.
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
