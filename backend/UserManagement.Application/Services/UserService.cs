
using UserManagement.Application.DTOs;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Mappings;
using Microsoft.AspNetCore.Identity;
using UserManagement.Domain.Entities;
using UserManagement.Application.DTOs.Common;

namespace UserManagement.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ICurrentUserService _currentUserService;

    public UserService( IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher,
    ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _currentUserService = currentUserService;
    }


    public async Task<UserResponseDto?> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return null;
        }

        return UserMapping.ToResponseDto(user);
    }


public async Task<PagedResultDto<UserResponseDto>> GetPagedAsync(
    int page,
    int pageSize,
    string? search,
    byte? roleId,
    bool? isActive)
{
    // Validar los parámetros de paginación.
    if (page < 1)
        throw new ArgumentException("La página debe ser mayor que cero.");

    if (pageSize < 1 || pageSize > 100)
        throw new ArgumentException(
            "El tamaño de página debe estar entre 1 y 100.");

    // Consultar el repositorio.
    var result = await _userRepository.GetPagedAsync(
        page,
        pageSize,
        search,
        roleId,
        isActive
    );

    // Convertir las entidades a DTO.
    var usersDto = result.Users
        .Select(user => UserMapping.ToResponseDto(user))
        .ToList();

    return new PagedResultDto<UserResponseDto>
    {
        Items = usersDto,
        TotalCount = result.TotalCount,
        Page = page,
        PageSize = pageSize
    };
}


   
public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {  if (!_currentUserService.IsAuthenticated)
    {
        throw new UnauthorizedAccessException(
            "El usuario no está autenticado.");
    }
    if (_currentUserService.RoleId == 3)
{
    throw new UnauthorizedAccessException(
        "Los usuarios Viewer no tienen permisos para realizar esta operación."
    );
}
    // 1. Normalizar el correo.
    var email = dto.Email.Trim();

    // 2. Comprobar si el correo ya existe.
    bool emailExists = await _userRepository
        .ExistsByEmailAsync(email);

    if (emailExists)
    {
        throw new InvalidOperationException(
            "El correo electrónico ya está registrado.");
    }

    // 3. Comprobar que el rol exista.
    bool roleExists = await _userRepository
        .RoleExistsAsync(dto.RoleId);

    if (!roleExists)
    {
        throw new InvalidOperationException(
            "El rol seleccionado no existe.");
    }

    // Comprobar permisos para asignar roles.
    if (_currentUserService.RoleId != 1 && dto.RoleId == 1)
    {
        throw new UnauthorizedAccessException(
            "No tienes permisos para asignar el rol SuperAdmin.");
    }

    // 4. Crear la entidad.
    var user = new User
    {
        FirstName = dto.FirstName.Trim(),
        LastName = dto.LastName.Trim(),
        Email = email,
        RoleId = dto.RoleId,
        IsActive = true,
        CreatedAt = DateTime.UtcNow
    };

    // 5. Generar el hash de la contraseña.
    user.PasswordHash = _passwordHasher.HashPassword(
        user,
        dto.Password
    );

    // 6. Guardar en la base de datos.
    await _userRepository.AddAsync(user);

    // 7. Recuperar el usuario con su rol.
    var createdUser = await _userRepository
        .GetByIdAsync(user.UserId);

    if (createdUser == null)
    {
        throw new InvalidOperationException(
            "No fue posible recuperar el usuario creado.");
    }

    // 8. Convertir a DTO.
    return UserMapping.ToResponseDto(createdUser);
}




   
public async Task<UserResponseDto?> UpdateAsync(int id, UpdateUserDto dto)
{
    if (!_currentUserService.IsAuthenticated)
    {
        throw new UnauthorizedAccessException(
            "El usuario no está autenticado.");
    }
    if (_currentUserService.RoleId == 3)
{
    throw new UnauthorizedAccessException(
        "Los usuarios Viewer no tienen permisos para realizar esta operación."
    );
}

    var user = await _userRepository.GetByIdAsync(id);

    if (user == null)
    {
        return null;
    }

    var email = dto.Email.Trim();

    var existingUser = await _userRepository
        .GetByEmailAsync(email);

    if (existingUser != null && existingUser.UserId != id)
    {
        throw new InvalidOperationException(
            "El correo electrónico ya está registrado.");
    }

    bool roleExists = await _userRepository
        .RoleExistsAsync(dto.RoleId);

    if (!roleExists)
    {
        throw new InvalidOperationException(
            "El rol seleccionado no existe.");
    }

    bool isSuperAdmin = _currentUserService.RoleId == 1;

    if (!isSuperAdmin && dto.RoleId == 1)
    {
        throw new UnauthorizedAccessException(
            "No tienes permisos para asignar el rol SuperAdmin.");
    }

    if (!isSuperAdmin && user.RoleId == 1)
    {
        throw new UnauthorizedAccessException(
            "No tienes permisos para modificar un SuperAdmin.");
    }

    if (user.RoleId == 1 && dto.RoleId != 1)
{
    int activeSuperAdmins = await _userRepository
        .CountActiveSuperAdminsAsync();

    if (activeSuperAdmins <= 1)
    {
        throw new InvalidOperationException(
            "No se puede cambiar el rol del último SuperAdmin activo."
        );
    }
}

    user.FirstName = dto.FirstName.Trim();
    user.LastName = dto.LastName.Trim();
    user.Email = email;
    user.RoleId = dto.RoleId;
    user.UpdatedAt = DateTime.UtcNow;

    await _userRepository.UpdateAsync(user);

    var updatedUser = await _userRepository.GetByIdAsync(id);

    if (updatedUser == null)
    {
        return null;
    }

    return UserMapping.ToResponseDto(updatedUser);
}




    public async Task<bool> DeactivateAsync(int id)
    {   if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException(
                "El usuario no está autenticado.");
        }

        if (_currentUserService.RoleId == 3)
        {
            throw new UnauthorizedAccessException(
                "Los usuarios Viewer no pueden realizar esta operación.");
        }
        // 1. Buscar usuario.
        var user = await _userRepository.GetByIdAsync(id);

        // 2. Si no existe, devolver false.
        if (user == null)
        {
            return false;
        }

        if (_currentUserService.UserId == user.UserId)
{
    throw new UnauthorizedAccessException(
        "No puedes desactivar o eliminar tu propia cuenta.");
}

        bool isSuperAdmin = _currentUserService.RoleId == 1;

if (!isSuperAdmin && user.RoleId == 1)
{
    throw new UnauthorizedAccessException(
        "No tienes permisos para administrar un SuperAdmin.");
}


        // Evitar desactivar al último SuperAdmin activo.
        if (user.RoleId == 1)
        {
            int activeSuperAdmins = await _userRepository
                .CountActiveSuperAdminsAsync();

            if (activeSuperAdmins <= 1)
            {
                throw new InvalidOperationException(
                    "No se puede desactivar al último SuperAdmin activo.");
            }
        }


        // 3. Desactivar usuario.
        user.IsActive = false;

        // 4. Actualizar fecha de modificación.
        user.UpdatedAt = DateTime.UtcNow;

        // 5. Guardar cambios.
        await _userRepository.UpdateAsync(user);

        // 6. Devolver true.
        return true;
    }



    public async Task<bool> DeleteAsync(int id)
    {  if (!_currentUserService.IsAuthenticated)
        {
            throw new UnauthorizedAccessException(
                "El usuario no está autenticado.");
        }

        if (_currentUserService.RoleId == 3)
        {
            throw new UnauthorizedAccessException(
                "Los usuarios Viewer no pueden realizar esta operación.");
        }
        // 1. Buscar usuario.
        var user = await _userRepository.GetByIdAsync(id);

        // 2. Si no existe, devolver false.
        if (user == null)
        {
            return false;
        }

        if (_currentUserService.UserId == user.UserId)
{
    throw new UnauthorizedAccessException(
        "No puedes desactivar o eliminar tu propia cuenta.");
}

        bool isSuperAdmin = _currentUserService.RoleId == 1;

if (!isSuperAdmin && user.RoleId == 1)
{
    throw new UnauthorizedAccessException(
        "No tienes permisos para administrar un SuperAdmin.");
}

          // Evitar desactivar al último SuperAdmin activo.
        if (user.RoleId == 1)
        {
            int activeSuperAdmins = await _userRepository
                .CountActiveSuperAdminsAsync();

            if (activeSuperAdmins <= 1)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar al último SuperAdmin activo.");
            }
        }

        // 3. Desactivar usuario.
        user.IsActive = false;

        // 4. Registrar fecha de eliminación.
        user.DeletedAt = DateTime.UtcNow;

        // 5. Actualizar fecha de modificación.
        user.UpdatedAt = DateTime.UtcNow;

        // 6. Guardar cambios.
        await _userRepository.UpdateAsync(user);

        // 7. Devolver true.
        return true;
    }

}
