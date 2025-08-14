using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace App01.Api.Filters;

public class FluentValidationSingleErrorFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.ModelState.IsValid)
        {
            var firstError = context.ModelState
                .SelectMany(x => x.Value!.Errors)
                .Select(x => x.ErrorMessage)
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(firstError))
            {
                context.Result = new BadRequestObjectResult(firstError);
                return;
            }
        }

        await next();
    }
}
