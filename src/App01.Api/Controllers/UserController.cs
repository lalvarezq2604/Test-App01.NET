using App01.Application.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App01.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class UserController(
        IUserService service,
        ExceptionHelper exception
    ) : ControllerBase
{
    private readonly IUserService _service = service;
    private readonly ExceptionHelper _exception = exception;

    #region GET
    [HttpGet]
    public Task<IActionResult> Search([FromQuery] Query.UserSearch query) =>
        _exception.TryCatchActionAsync(async () =>
        {
            var result = await _service.Search(query);
            if (!result.IsSuccess) return BadRequest(result.Error);

            BaseResponse<BasePaginator<Response.User>> response = new()
            {
                Data = result.Data,
                Message = ""
            };

            return Ok(response);
        });
    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) =>
        _exception.TryCatchActionAsync(async () =>
        {
            var result = await _service.Get(id);
            if (!result.IsSuccess) return BadRequest(result.Error);
            if (result.Data == null) return NotFound();

            BaseResponse<Response.User> response = new()
            {
                Data = result.Data,
                Message = ""
            };

            return Ok(response);
        });
    #endregion

    #region POST
    [HttpPost]
    public Task<IActionResult> Create([FromBody] Request.UserCreate request) =>
        _exception.TryCatchActionAsync(async () =>
        {
            var result = await _service.Create(request);
            if (!result.IsSuccess) return BadRequest(result.Error);
            if (result.Data == null) return NotFound();

            BaseResponse<Response.User> response = new()
            {
                Data = result.Data,
                Message = ""
            };

            return Ok(response);
        });
    #endregion

    #region PUT
    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromBody] Request.UserUpdate request) =>
        _exception.TryCatchActionAsync(async () =>
        {
            request.Id = id;
            var result = await _service.Update(request);
            if (!result.IsSuccess) return BadRequest(result.Error);
            if (result.Data == null) return NotFound();

            BaseResponse<Response.User> response = new()
            {
                Data = result.Data,
                Message = ""
            };

            return Ok(response);
        });
    #endregion
}
