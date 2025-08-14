using App01.Application.Contracts.Query;
using App01.Application.Contracts.Request;
using App01.Application.Helper;
using App01.Application.Services.Interface;
using App01.CrossCutting.Helper;
using App01.Infrastructure.Repositories;

namespace App01.Application.Services.Implementation;

public class UserService(
        IUnitOfWork unitOfWork,
        ExceptionHelper exception,
        DateHelper date
    ) : IUserService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ExceptionHelper _exception = exception;
    private readonly DateHelper _date = date;

    public Task<BaseTransaction<Response.User?>> Create(UserCreate request) =>
        _exception.TryCatchWrapperAsync(async () =>
        {
            int userId;

            Entity.UserInsertRequest entity = new()
            {
                Active = request.Active,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                RoleId = request.RoleId,
                UserName = request.UserName,
                Password = EncrypHelper.GetEncryp(request.Password),
                CurrentDate = _date.GetDate()
            };

            var result = await _unitOfWork.User.Create(entity);
            if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };
            if (!result.Data.IsSuccess) return new() { IsSuccess = false, Error = result.Data.Message };

            userId = result.Data.Id;

            return await Get(userId);
        });
    public Task<BaseTransaction<Response.User?>> Get(int id) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<Response.User?>>(async () =>
        {
            var result = await _unitOfWork.User.Get(id);
            if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };

            var data = result.Data;

            return new() { IsSuccess = true, Data = data == null ? null : ConvertToResponse(data) };
        });
    public Task<BaseTransaction<BasePaginator<Response.User>>> Search(UserSearch query) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<BasePaginator<Response.User>>>(async () =>
        {
            var result = await _unitOfWork.User.Search(new()
            {
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                SearchTerm = query.SearchTerm,
                SortColumn = query.SortColumn,
                SortDirection = query.SortDirection
            });

            if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };
            if (result.Data == null) return new() { IsSuccess = false, Error = "No resultado." };
            var data = result.Data;

            return new()
            {
                IsSuccess = true,
                Data = new()
                {
                    Records = data.Records.Select(ConvertToResponse),
                    TotalPages = data.TotalPages,
                    TotalRecords = data.TotalRecords
                }
            };
        });
    public Task<BaseTransaction<Response.User?>> Update(UserUpdate request) =>
        _exception.TryCatchWrapperAsync(async () =>
        {
            int userId;

            Entity.UserUpdateRequest entity = new()
            {
                UserId = request.Id,
                Active = request.Active,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                RoleId = request.RoleId,
                UserName = request.UserName,
                CurrentDate = _date.GetDate()
            };

            var result = await _unitOfWork.User.Update(entity);
            if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };
            if (!result.Data.IsSuccess) return new() { IsSuccess = false, Error = result.Data.Message };

            userId = result.Data.Id;

            return await Get(userId);
        });


    private Response.User ConvertToResponse(Entity.UserGetResult entity) =>
        new()
        {
            Active = entity.Active,
            CreatedAt = entity.CreatedAt,
            Email = entity.Email,
            FirstName = entity.FirstName,
            Id = entity.Id,
            LastName = entity.LastName, 
            Phone = entity.Phone,
            Role = entity.Role,
            RoleId = entity.RoleId,
            UserName = entity.UserName,
            UpdatedAt = entity.UpdatedAt ?? entity.CreatedAt
        };
    private Response.User ConvertToResponse(Entity.UserListResult entity) =>
        new()
        {
            Active = entity.Active,
            CreatedAt = entity.CreatedAt,
            Email = entity.Email,
            FirstName = entity.FirstName,
            Id = entity.Id,
            LastName = entity.LastName,
            Phone = entity.Phone,
            Role = entity.Role,
            RoleId = entity.RoleId,
            UserName = entity.UserName,
            UpdatedAt = entity.UpdatedAt ?? entity.CreatedAt
        };
}