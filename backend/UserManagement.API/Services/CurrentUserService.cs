
using System.Security.Claims;
using UserManagement.Application.Interfaces;

namespace UserManagement.API.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User =>
        _httpContextAccessor.HttpContext?.User;

    public int UserId
    {
        get
        {
            var value = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(value, out int userId) ? userId : 0;
        }
    }

    public byte RoleId
    {
        get
        {
            var value = User?.FindFirst("role_id")?.Value;

            return byte.TryParse(value, out byte roleId) ? roleId : (byte)0;
        }
    }

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated ?? false;
}
