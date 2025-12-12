using Avaliacao.Siemens.API.Services;
using Avaliacao.Siemens.API.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Avaliacao.Siemens.API.Controllers;

[ApiController]
public abstract class ApiBaseController : ControllerBase
{
    protected ActionResult<ApiResponse<T>> FromServiceResult<T>(ServiceResult<T> result)
    {
        if (result.Success)
        {
            return Ok(ApiResponse<T>.Ok(result.Data!));
        }

        return result.ErrorType switch
        {
            ServiceErrorType.NotFound => NotFound(ApiResponse<T>.Fail(result.Message)),
            ServiceErrorType.Conflict => Conflict(ApiResponse<T>.Fail(result.Message)),
            ServiceErrorType.Validation => BadRequest(ApiResponse<T>.Fail(result.Message)),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<T>.Fail("Erro desconhecido ao processar a requisição."))
        };
    }
}
