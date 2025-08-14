namespace App01.Infrastructure.Repositories.Interface;

public interface IUserRepository
{
    Task<BaseTransaction<Entity.UserGetResult?>> Get(int id);
    Task<BaseTransaction<BasePaginator<Entity.UserListResult>>> Search(Entity.UserListRequest request);
    Task<BaseTransaction<SQLResult>> Create(Entity.UserInsertRequest request);
    Task<BaseTransaction<SQLResult>> Update(Entity.UserUpdateRequest request);
    Task<BaseTransaction<int>> Login(Entity.UserLoginRequest request);
}