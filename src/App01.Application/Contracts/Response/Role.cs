namespace App01.Application.Contracts.Response;

public class Role
{
    public int Id { get; set; }
    public string InternalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool Active { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsSystem { get; set; }
}
