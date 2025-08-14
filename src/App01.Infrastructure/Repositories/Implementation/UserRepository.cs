namespace App01.Infrastructure.Repositories.Implementation;

public class UserRepository(
        IExecuter executer,
        ExceptionHelper exception
    ) : IUserRepository
{
    private readonly IExecuter _executer = executer;
    private readonly ExceptionHelper _exception = exception;

    public Task<BaseTransaction<SQLResult>> Create(Entity.UserInsertRequest request) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<SQLResult>>(async () =>
        {
            string sql = "USP_USER_INSERT";
            DynamicParameters prms = new();
            prms.Add("@FirstName", request.FirstName, DbType.String, ParameterDirection.Input);
            prms.Add("@LastName", request.LastName, DbType.String, ParameterDirection.Input);
            prms.Add("@UserName", request.UserName, DbType.String, ParameterDirection.Input);
            prms.Add("@Password", request.Password, DbType.String, ParameterDirection.Input);
            prms.Add("@Email", request.Email, DbType.String, ParameterDirection.Input);
            prms.Add("@Phone", request.Phone, DbType.String, ParameterDirection.Input);
            prms.Add("@RoleId", request.RoleId, DbType.Int32, ParameterDirection.Input);
            prms.Add("@Active", request.Active, DbType.Boolean, ParameterDirection.Input);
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
    public Task<BaseTransaction<Entity.UserGetResult?>> Get(int id) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<Entity.UserGetResult?>>(async () =>
        {
            string sql = "USP_USER_GET";
            DynamicParameters prms = new();
            prms.Add("@UserId", id, DbType.Int32, ParameterDirection.Input);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryFirstOrDefaultAsync<Entity.UserGetResult>(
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
    public Task<BaseTransaction<int>> Login(Entity.UserLoginRequest request) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<int>>(async () =>
        {
            string sql = "USP_USER_LOGIN";
            DynamicParameters prms = new();
            prms.Add("@UserName", request.UserName, DbType.String, ParameterDirection.Input);
            prms.Add("@Password", request.Password, DbType.String, ParameterDirection.Input);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryFirstAsync<int>(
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
    public Task<BaseTransaction<BasePaginator<Entity.UserListResult>>> Search(Entity.UserListRequest request) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<BasePaginator<Entity.UserListResult>>>(async () =>
        {
            string sql = "USP_USER_LIST";
            DynamicParameters parameters = new();
            parameters.Add("@PageSize", request.PageSize, DbType.Int32);
            parameters.Add("@PageNumber", request.PageNumber, DbType.Int32);
            parameters.Add("@SearchTerm", request.SearchTerm, DbType.String);
            parameters.Add("@SortColumn", request.SortColumn, DbType.String);
            parameters.Add("@SortDirection", request.SortDirection, DbType.String);
            parameters.Add("@TotalPages", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@TotalRecords", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var result = await _executer.ExecuteCommand(
                conn => conn.QueryAsync<Entity.UserListResult>(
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
    public Task<BaseTransaction<SQLResult>> Update(Entity.UserUpdateRequest request) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<SQLResult>>(async () =>
        {
            string sql = "USP_USER_INSERT";
            DynamicParameters prms = new();
            prms.Add("@UserId", request.UserId, DbType.Int32, ParameterDirection.Input);
            prms.Add("@FirstName", request.FirstName, DbType.String, ParameterDirection.Input);
            prms.Add("@LastName", request.LastName, DbType.String, ParameterDirection.Input);
            prms.Add("@UserName", request.UserName, DbType.String, ParameterDirection.Input);
            prms.Add("@Email", request.Email, DbType.String, ParameterDirection.Input);
            prms.Add("@Phone", request.Phone, DbType.String, ParameterDirection.Input);
            prms.Add("@RoleId", request.RoleId, DbType.Int32, ParameterDirection.Input);
            prms.Add("@Active", request.Active, DbType.Boolean, ParameterDirection.Input);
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
