using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Presentation.Common
{
    [ApiController]
    public abstract class ApiBaseController : ControllerBase
    {
        protected IActionResult Problem(List<Error> errors)
        {
            if (errors.TrueForAll(e => e.Type == ErrorType.Validation))
            {
                var modelState = new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary();

                foreach (var error in errors)
                {
                    modelState.AddModelError(error.Code, error.Description);
                }

                return ValidationProblem(modelState);
            }

            var first = errors[0];

            var statusCode = first.Type switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest
            };

            return Problem(statusCode: statusCode, title: first.Code, detail: first.Description);
        }
    }
}
