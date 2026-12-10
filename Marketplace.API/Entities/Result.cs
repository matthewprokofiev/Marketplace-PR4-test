using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Entities;

public class Result<T>
{
    public ResultStatus Status { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
}

public enum ResultStatus
{
    Success,
    NotFound,
    InvalidData,
    Conflict,
    Created
}

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        return result.Status switch
        {
            ResultStatus.Success => new OkObjectResult(result.Data),
            ResultStatus.NotFound => new NotFoundObjectResult(result.Message),
            ResultStatus.InvalidData => new BadRequestObjectResult(result.Message),
            ResultStatus.Conflict => new ConflictObjectResult(result.Message),
            ResultStatus.Created => new ObjectResult(result.Data) { StatusCode = StatusCodes.Status201Created },
            _ => new StatusCodeResult(500)
        };
    }
}
