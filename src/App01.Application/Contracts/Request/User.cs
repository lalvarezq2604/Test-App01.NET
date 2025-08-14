namespace App01.Application.Contracts.Request;

public class UserCreate : User
{
    public string Password { get; set; } = string.Empty;
}

public class UserUpdate : User
{
    [JsonIgnore]
    public int Id { get; set; }
}

public class User
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = null;
    public int RoleId { get; set; }
    public bool Active { get; set; }
}
