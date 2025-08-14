namespace App01.Application.Contracts.Request;

public class Role
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string InternalId { get; set; } = string.Empty;
    public bool Active { get; set; }
    public bool IsSystem { get; set; }
}
