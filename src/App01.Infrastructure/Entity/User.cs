namespace App01.Infrastructure.Entity;

#region USP_USER_GET
public class UserGetResult
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = null;
    public DateTime? UpdatedAt { get; set; } = null;
    public DateTime CreatedAt { get; set; }
    public int RoleId { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool Active { get; set; }
}
#endregion

#region USP_USER_LIST
public class UserListRequest
{
    public int? PageSize { get; set; } = null;
    public int? PageNumber { get; set; } = null;
    public string? SearchTerm { get; set; } = null;
    public string? SortColumn { get; set; } = null;
    public string? SortDirection { get; set; } = null;
}
public class UserListResult
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = null;
    public DateTime? UpdatedAt { get; set; } = null;
    public DateTime CreatedAt { get; set; }
    public int RoleId { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool Active { get; set; }
}
#endregion

#region USP_USER_INSERT
public class UserInsertRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = null;
    public int RoleId { get; set; }
    public bool Active { get; set; }
    public DateTime CurrentDate { get; set; }
}
#endregion

#region USP_USER_UPDATE
public class UserUpdateRequest
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = null;
    public int RoleId { get; set; }
    public bool Active { get; set; }
    public DateTime CurrentDate { get; set; }
}
#endregion

#region USP_USER_LOGIN
public class UserLoginRequest
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
#endregion