namespace App01.Application.Contracts.Response;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = null;
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public int RoleId { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool Active { get; set; }
}
