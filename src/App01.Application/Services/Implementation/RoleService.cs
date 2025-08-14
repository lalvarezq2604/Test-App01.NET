using App01.Application.Contracts.Query;
using App01.Application.Services.Interface;
using App01.CrossCutting.Helper;
using App01.Infrastructure.Repositories;

namespace App01.Application.Services.Implementation;

public class RoleService(
        IUnitOfWork unitOfWork,
        ExceptionHelper exception,
        DateHelper date
    ) : IRoleService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ExceptionHelper _exception = exception;
    private readonly DateHelper _date = date;

    public Task<BaseTransaction<Response.Role?>> Create(Request.Role request) =>
        _exception.TryCatchWrapperAsync(async() =>
        {
            int roleId;

            Entity.RoleInsertRequest entity = new()
            {
                Active = request.Active,
                Name = request.Name,
                InternalId = request.InternalId,
                IsSystem = request.IsSystem,
                CurrentDate = _date.GetDate()
            };

            var result = await _unitOfWork.Role.Create(entity);
            if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };
            if (!result.Data.IsSuccess) return new() { IsSuccess = false, Error = result.Data.Message };

            roleId = result.Data.Id;

            return await Get(roleId);
        });
    public Task<BaseTransaction<Response.Role?>> Delete(int id) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<Response.Role?>>(async() =>
        {
            var resultGet = await Get(id);
            if (!resultGet.IsSuccess) return new() { IsSuccess = false, Error = resultGet.Error };
            
            var data = resultGet.Data;

            if (data != null)
            {
                var result = await _unitOfWork.Role.Delete(id);
                if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };
                if (!result.Data.IsSuccess) return new() { IsSuccess = false, Error = result.Data.Message };
            }

            return new() { IsSuccess = true, Data = data };
        });
    public Task<BaseTransaction<Response.Role?>> Get(int id) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<Response.Role?>>(async () =>
        {
            var result = await _unitOfWork.Role.Get(id);
            if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };
            var data = result.Data;
            return new() { IsSuccess = true, Data = data == null ? null : ConvertToResponse(data) };
        });
    public Task<BaseTransaction<BasePaginator<Response.Role>>> Search(RoleSearch query) =>
        _exception.TryCatchWrapperAsync<BaseTransaction<BasePaginator<Response.Role>>>(async () =>
        {
            var result = await _unitOfWork.Role.Search(new()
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
    public Task<BaseTransaction<Response.Role?>> Update(Request.Role request) =>
        _exception.TryCatchWrapperAsync(async () =>
        {
            int roleId;

            Entity.RoleUpdateRequest entity = new()
            {
                RoleId = request.Id,
                Active = request.Active,
                Name = request.Name,
                InternalId = request.InternalId,
                IsSystem = request.IsSystem,
                CurrentDate = _date.GetDate()
            };

            var result = await _unitOfWork.Role.Update(entity);
            if (!result.IsSuccess) return new() { IsSuccess = false, Error = result.Error };
            if (!result.Data.IsSuccess) return new() { IsSuccess = false, Error = result.Data.Message };

            roleId = result.Data.Id;

            return await Get(roleId);
        });


    private Response.Role ConvertToResponse(Entity.RoleGetResult entity) =>
        new()
        {
            Active = entity.Active,
            Name = entity.Name,
            IsSystem = entity.IsSystem,
            CreatedAt = entity.CreatedAt,
            Id = entity.Id,
            InternalId = entity.InternalId,
            UpdatedAt = entity.UpdatedAt ?? entity.CreatedAt,
        };
    private Response.Role ConvertToResponse(Entity.RoleListResult entity) =>
        new()
        {
            Active = entity.Active,
            Name = entity.Name,
            IsSystem = entity.IsSystem,
            CreatedAt = entity.CreatedAt,
            Id = entity.Id,
            InternalId = entity.InternalId,
            UpdatedAt = entity.UpdatedAt ?? entity.CreatedAt,
        };
}
