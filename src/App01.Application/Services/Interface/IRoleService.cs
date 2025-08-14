namespace App01.Application.Services.Interface;

public interface IRoleService
{
    Task<BaseTransaction<BasePaginator<Response.Role>>> Search(Query.RoleSearch query);
    Task<BaseTransaction<Response.Role?>> Get(int id);
    Task<BaseTransaction<Response.Role?>> Create(Request.Role request);
    Task<BaseTransaction<Response.Role?>> Update(Request.Role request);
    Task<BaseTransaction<Response.Role?>> Delete(int id);
}