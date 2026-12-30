
using UserManagement.Application.DTOs;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Services;
using UserManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace UserManagement.Tests;

public class UserServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldThrowUnauthorized_WhenUserIsViewer()
    {
        var repository = new FakeUserRepository();
        var currentUser = new FakeCurrentUserService
        {
            UserId = 3,
            RoleId = 3,
            IsAuthenticated = true
        };

        var service = CreateService(repository, currentUser);

        var dto = new CreateUserDto
        {
            FirstName = "Juan",
            LastName = "Perez",
            Email = "juan@example.com",
            Password = "Password123",
            RoleId = 2
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CreateAsync(dto)
        );
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowUnauthorized_WhenAdminAssignsSuperAdmin()
    {
        var repository = new FakeUserRepository
        {
            RoleExists = true
        };

        var currentUser = new FakeCurrentUserService
        {
            UserId = 2,
            RoleId = 2,
            IsAuthenticated = true
        };

        var service = CreateService(repository, currentUser);

        var dto = new CreateUserDto
        {
            FirstName = "Nuevo",
            LastName = "Administrador",
            Email = "nuevo@example.com",
            Password = "Password123",
            RoleId = 1
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CreateAsync(dto)
        );
    }

    [Fact]
    public async Task DeactivateAsync_ShouldThrowInvalidOperation_WhenLastSuperAdminIsDeactivated()
    {
        var repository = new FakeUserRepository
        {
            UserToReturn = new User
            {
                UserId = 1,
                FirstName = "Super",
                LastName = "Admin",
                Email = "super@example.com",
                RoleId = 1,
                IsActive = true
            },
            ActiveSuperAdmins = 1
        };

        var currentUser = new FakeCurrentUserService
        {
            UserId = 2,
            RoleId = 1,
            IsAuthenticated = true
        };

        var service = CreateService(repository, currentUser);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeactivateAsync(1)
        );
    }

    [Fact]
    public async Task DeactivateAsync_ShouldThrowUnauthorized_WhenUserDeactivatesItself()
    {
        var repository = new FakeUserRepository
        {
            UserToReturn = new User
            {
                UserId = 1,
                FirstName = "Super",
                LastName = "Admin",
                Email = "super@example.com",
                RoleId = 1,
                IsActive = true
            }
        };

        var currentUser = new FakeCurrentUserService
        {
            UserId = 1,
            RoleId = 1,
            IsAuthenticated = true
        };

        var service = CreateService(repository, currentUser);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.DeactivateAsync(1)
        );
    }

    private static UserService CreateService(
        IUserRepository repository,
        ICurrentUserService currentUser)
    {
        return new UserService(
            repository,
            new PasswordHasher<User>(),
            currentUser
        );
    }

    private class FakeCurrentUserService : ICurrentUserService
    {
        public int UserId { get; set; }
        public byte RoleId { get; set; }
        public bool IsAuthenticated { get; set; }
    }

    private class FakeUserRepository : IUserRepository
    {
        public User? UserToReturn { get; set; }
        public bool RoleExists { get; set; }
        public int ActiveSuperAdmins { get; set; }

        public Task<User?> GetByIdAsync(int id)
        {
            return Task.FromResult(UserToReturn);
        }

        public Task<(IEnumerable<User> Users, int TotalCount)> GetPagedAsync(
            int page,
            int pageSize,
            string? search,
            byte? roleId,
            bool? isActive)
        {
            return Task.FromResult(
                ((IEnumerable<User>)new List<User>(), 0)
            );
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            return Task.FromResult<User?>(null);
        }

        public Task AddAsync(User user)
        {
            return Task.CompletedTask;
        }

        public Task UpdateAsync(User user)
        {
            return Task.CompletedTask;
        }

        public Task<bool> ExistsByEmailAsync(string email)
        {
            return Task.FromResult(false);
        }

        public Task<bool> RoleExistsAsync(byte roleId)
        {
            return Task.FromResult(RoleExists);
        }

        public Task<int> CountActiveSuperAdminsAsync()
        {
            return Task.FromResult(ActiveSuperAdmins);
        }
    }
}
