
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.API.Initialization;

public class SuperAdminInitializer
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public SuperAdminInitializer(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task InitializeAsync()
    {
        // Si ya existe un SuperAdmin activo, no hacemos nada.
        if (await _userRepository.CountActiveSuperAdminsAsync() > 0)
            return;

        var email = _configuration["InitialAdmin:Email"];
        var password = _configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Faltan las credenciales iniciales del SuperAdmin."
            );
        }

        email = email.Trim();

        if (password.Length < 12)
        {
            throw new InvalidOperationException(
                "La contraseña inicial debe tener al menos 12 caracteres."
            );
        }

        if (await _userRepository.ExistsByEmailAsync(email))
        {
            throw new InvalidOperationException(
                "El correo inicial ya está registrado. Verifica la base de datos."
            );
        }

        if (!await _userRepository.RoleExistsAsync(1))
        {
            throw new InvalidOperationException(
                "No existe el rol SuperAdmin en la base de datos."
            );
        }

        var user = new User
        {
            FirstName = "Administrador",
            LastName = "Inicial",
            Email = email,
            RoleId = 1,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            password
        );

        await _userRepository.AddAsync(user);
    }
}
