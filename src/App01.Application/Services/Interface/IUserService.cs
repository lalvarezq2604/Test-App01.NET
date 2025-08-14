namespace App01.Application.Services.Interface;

public interface IUserService
{
    Task<BaseTransaction<BasePaginator<Response.User>>> Search(Query.UserSearch query);
    Task<BaseTransaction<Response.User?>> Get(int id);
    Task<BaseTransaction<Response.User?>> Create(Request.UserCreate request);
    Task<BaseTransaction<Response.User?>> Update(Request.UserUpdate request);
}
