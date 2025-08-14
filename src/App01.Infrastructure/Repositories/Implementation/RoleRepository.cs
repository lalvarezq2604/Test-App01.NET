namespace App01.Infrastructure.Repositories.Implementation;

public class RoleRepository(
        IExecuter executer,
        ExceptionHelper exception
    ) : IRoleRepository
{
    private readonly IExecuter _executer = executer;
    private readonly ExceptionHelper _exception = exception;
    public Task<BaseTransaction<SQLResult>> Create(Entity.RoleInsertRequest request) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<SQLResult>>(async () =>
        {
            string sql = "USP_ROLE_INSERT";
            DynamicParameters prms = new();

            prms.Add("@Name", request.Name, DbType.String, ParameterDirection.Input);
            prms.Add("@InternalId", request.InternalId, DbType.String, ParameterDirection.Input);
            prms.Add("@Active", request.Active, DbType.Boolean, ParameterDirection.Input);
            prms.Add("@IsSystem", request.IsSystem, DbType.Boolean, ParameterDirection.Input);
            prms.Add("@CurrentDate", request.CurrentDate, DbType.DateTime, ParameterDirection.Input);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryFirstAsync<SQLResult>(
                    sql,
                    prms,
                    commandType: CommandType.StoredProcedure));

            _executer.CloseConnection();

            return new()
            {
                Data = result,
                IsSuccess = true
            };
        });

    public Task<BaseTransaction<SQLResult>> Delete(int id) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<SQLResult>>(async () =>
        {
            string sql = "USP_ROLE_DELETE";
            DynamicParameters prms = new();
            prms.Add("@RoleId", id, DbType.Int32, ParameterDirection.Input);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryFirstAsync<SQLResult>(
                    sql,
                    prms,
                    commandType: CommandType.StoredProcedure));

            _executer.CloseConnection();

            return new()
            {
                Data = result,
                IsSuccess = true
            };
        });

    public Task<BaseTransaction<Entity.RoleGetResult?>> Get(int id) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<Entity.RoleGetResult?>>(async () =>
        {
            string sql = "USP_ROLE_GET";
            DynamicParameters prms = new();
            prms.Add("@RoleId",id, DbType.Int32, ParameterDirection.Input);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryFirstOrDefaultAsync<Entity.RoleGetResult>(
                    sql,
                    prms,
                    commandType: CommandType.StoredProcedure));

            _executer.CloseConnection();

            return new()
            {
                Data = result,
                IsSuccess = true
            };
        });
    public Task<BaseTransaction<BasePaginator<Entity.RoleListResult>>> Search(Entity.RoleListRequest request) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<BasePaginator<Entity.RoleListResult>>>(async() =>
        {
            string sql = "USP_ROLE_LIST";
            DynamicParameters parameters = new();
            parameters.Add("@PageSize", request.PageSize, DbType.Int32);
            parameters.Add("@PageNumber", request.PageNumber, DbType.Int32);
            parameters.Add("@SearchTerm", request.SearchTerm, DbType.String);
            parameters.Add("@SortColumn", request.SortColumn, DbType.String);
            parameters.Add("@SortDirection", request.SortDirection, DbType.String);
            parameters.Add("@TotalPages", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@TotalRecords", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryAsync<Entity.RoleListResult>(
                    sql,
                    parameters,
                    commandType: CommandType.StoredProcedure));

            int totalPages = parameters.Get<int>("@TotalPages");
            int totalRecords = parameters.Get<int>("@TotalRecords");

            _executer.CloseConnection();

            return new()
            {
                IsSuccess = true,
                Data = new()
                {
                    Records = result,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords
                }
            };
        });
    public Task<BaseTransaction<SQLResult>> Update(Entity.RoleUpdateRequest request) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<SQLResult>>(async () =>
        {
            string sql = "USP_ROLE_UPDATE";
            DynamicParameters prms = new();

            prms.Add("@RoleId", request.RoleId, DbType.Int32, ParameterDirection.Input);
            prms.Add("@Name", request.Name, DbType.String, ParameterDirection.Input);
            prms.Add("@InternalId", request.InternalId, DbType.String, ParameterDirection.Input);
            prms.Add("@Active", request.Active, DbType.Boolean, ParameterDirection.Input);
            prms.Add("@IsSystem", request.IsSystem, DbType.Boolean, ParameterDirection.Input);
            prms.Add("@CurrentDate", request.CurrentDate, DbType.DateTime, ParameterDirection.Input);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryFirstAsync<SQLResult>(
                    sql,
                    prms,
                    commandType: CommandType.StoredProcedure));

            _executer.CloseConnection();

            return new()
            {
                Data = result,
                IsSuccess = true
            };
        });
}