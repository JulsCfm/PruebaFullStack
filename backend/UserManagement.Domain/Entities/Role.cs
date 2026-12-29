
namespace UserManagement.Domain.Entities;

public class Role
{
    public byte RoleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Relación con los usuarios
    public ICollection<User> Users { get; set; } = new List<User>();
}
