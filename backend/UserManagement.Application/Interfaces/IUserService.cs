
using UserManagement.Application.DTOs;
using UserManagement.Application.DTOs.Common;

namespace UserManagement.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto?> GetByIdAsync(int id);

    Task<PagedResultDto<UserResponseDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        byte? roleId,
        bool? isActive
    );

    Task<UserResponseDto> CreateAsync(CreateUserDto dto);

    Task<UserResponseDto?> UpdateAsync(int id, UpdateUserDto dto);

    Task<bool> DeactivateAsync(int id);

    Task<bool> DeleteAsync(int id);
}
