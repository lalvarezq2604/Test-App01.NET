namespace App01.Infrastructure.Repositories.Interface;

public interface IRoleRepository
{
    Task<BaseTransaction<SQLResult>> Create(Entity.RoleInsertRequest request);
    Task<BaseTransaction<SQLResult>> Update(Entity.RoleUpdateRequest request);
    Task<BaseTransaction<Entity.RoleGetResult?>> Get(int id);
    Task<BaseTransaction<BasePaginator<Entity.RoleListResult>>> Search(Entity.RoleListRequest request);
    Task<BaseTransaction<SQLResult>> Delete(int id);
}
