
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);

    Task<(IEnumerable<User> Users, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        byte? roleId,
        bool? isActive
    );

    Task<User?> GetByEmailAsync(string email);

    Task AddAsync(User user);

    Task UpdateAsync(User user);

    Task<bool> ExistsByEmailAsync(string email);

    Task<bool> RoleExistsAsync(byte roleId);

    Task<int> CountActiveSuperAdminsAsync();
    
}
