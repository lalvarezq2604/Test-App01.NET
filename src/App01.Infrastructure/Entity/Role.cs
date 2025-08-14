namespace App01.Infrastructure.Entity;

#region USP_ROLE_GET
public class RoleGetResult
{
    public int Id { get; set; }
    public string InternalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool Active { get; set; }
    public DateTime? UpdatedAt { get; set; } = null;
    public DateTime CreatedAt { get; set; }
    public bool IsSystem { get; set; }
}
#endregion

#region USP_ROLE_LIST
public class RoleListRequest
{
    public int? PageSize { get; set; } = null;
    public int? PageNumber { get; set; } = null;
    public string? SearchTerm { get; set; } = null;
    public string? SortColumn { get; set; } = null;
    public string? SortDirection { get; set; } = null;

}
public class RoleListResult
{
    public int Id { get; set; }
    public string InternalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool Active { get; set; }
    public DateTime? UpdatedAt { get; set; } = null;
    public DateTime CreatedAt { get; set; }
    public bool IsSystem { get; set; }
}
#endregion

#region USP_ROLE_INSERT
public class RoleInsertRequest
{
    public string Name { get; set; } = string.Empty;
    public bool Active { get; set; }
    public string InternalId { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public DateTime CurrentDate { get; set; }
}
#endregion

#region USP_ROLE_UPDATE
public class RoleUpdateRequest
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string InternalId { get; set; } = string.Empty;
    public bool Active { get; set; }
    public bool IsSystem { get; set; }
    public DateTime CurrentDate { get; set; }
}
#endregion