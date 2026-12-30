namespace UserManagement.Application.Interfaces;

public interface ICurrentUserService
{
    int UserId { get; }

    byte RoleId { get; }

    bool IsAuthenticated { get; }
}