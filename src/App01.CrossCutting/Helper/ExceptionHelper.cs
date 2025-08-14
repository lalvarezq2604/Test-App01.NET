using App01.CrossCutting.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace App01.CrossCutting.Helper;

public class ExceptionHelper
{
    public async Task<IActionResult> TryCatchActionAsync(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (ArgumentNullException ex)
        {
            return new BadRequestObjectResult(ex.Message);
        }
        catch (FormatException ex)
        {
            return new BadRequestObjectResult(ex.Message);
        }
        catch (SqlException ex)
        {
            return new BadRequestObjectResult(ex.Message);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult(ex.Message);
        }
    }
    public async Task<T> TryCatchWrapperAsync<T>(Func<Task<T>> func)
        where T : BaseTransaction, new()
    {
        try
        {
            return await func();
        }
        catch (ArgumentNullException ex)
        {
            return new() { IsSuccess = false, Error = ex.Message };
        }
        catch (IndexOutOfRangeException ex)
        {
            return new() { IsSuccess = false, Error = ex.Message };
        }
        catch (SqlException ex)
        {
            return new() { IsSuccess = false, Error = ex.Message };
        }
        catch (FormatException ex)
        {
            return new() { IsSuccess = false, Error = ex.Message };
        }
        catch (Exception ex)
        {
            return new() { IsSuccess = false, Error = ex.Message };
        }
    }
    public async Task<T> WrapperAsync<T>(Func<Task<T>> func)
    {
        return await func();
    }
    public async Task WrapperAsync(Func<Task> action)
    {
        await action();
    }
    public T Wrapper<T>(Func<T> func)
    {
        return func();
    }
}
