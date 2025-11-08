using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;

namespace Pubs.API.Filters
{
    public class ValidateModelFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(kvp => kvp.Value.Errors.Count > 0)
                    .Select(kvp => new
                    {
                        Field = kvp.Key,
                        Errors = kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    }).ToArray();

                var payload = new
                {
                    Title = "Validation failed",
                    Status = 400,
                    Errors = errors
                };

                context.Result = new BadRequestObjectResult(payload);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
