
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user =>
                user.UserId == id &&
                user.DeletedAt == null);
    }


public async Task<(IEnumerable<User> Users, int TotalCount)> GetPagedAsync(
    int page,
    int pageSize,
    string? search,
    byte? roleId,
    bool? isActive)
{
    var query = _context.Users
        .Include(user => user.Role)
        .Where(user => user.DeletedAt == null)
        .AsNoTracking();

    // Filtro por nombre, apellidos o correo.
    if (!string.IsNullOrWhiteSpace(search))
    {
        search = search.Trim();

        query = query.Where(user =>
            user.FirstName.Contains(search) ||
            user.LastName.Contains(search) ||
            user.Email.Contains(search));
    }

    // Filtro por rol.
    if (roleId.HasValue)
    {
        query = query.Where(user => user.RoleId == roleId.Value);
    }

    // Filtro por estado.
    if (isActive.HasValue)
    {
        query = query.Where(user => user.IsActive == isActive.Value);
    }

    // Contar antes de aplicar la paginación.
    int totalCount = await query.CountAsync();

    // Obtener únicamente los registros de la página solicitada.
    var users = await query
        .OrderBy(user => user.UserId)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return (users, totalCount);
}


    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user =>
                user.Email == email &&
                user.DeletedAt == null);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Users
            .AnyAsync(user => user.Email == email);
    }

    public async Task<bool> RoleExistsAsync(byte roleId)
    {
        return await _context.Roles
            .AnyAsync(role => role.RoleId == roleId);
    }

    public async Task<int> CountActiveSuperAdminsAsync()
    {
        return await _context.Users
            .CountAsync(user =>
                user.RoleId == 1 &&
                user.IsActive &&
                user.DeletedAt == null);
    }
}
