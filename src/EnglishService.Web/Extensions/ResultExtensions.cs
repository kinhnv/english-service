using Microsoft.AspNetCore.Http.HttpResults;

namespace EnglishService.Web.Extensions;

public static class ResultExtensions
{
  /// <summary>
  /// Maps Result to TypedResults for endpoints that return Created, ValidationProblem, or ProblemHttpResult
  /// </summary>
  public static Results<Created<TResponse>, ValidationProblem, ProblemHttpResult> ToCreatedResult<TValue, TResponse>(
    this Result<TValue> result,
    Func<TValue, string> locationBuilder,
    Func<TValue, TResponse> mapResponse)
  {
    return result.Status switch
    {
      ResultStatus.Ok => TypedResults.Created(locationBuilder(result.Value), mapResponse(result.Value)),
      ResultStatus.Invalid => TypedResults.ValidationProblem(
        result.ValidationErrors
          .GroupBy(e => e.Identifier ?? string.Empty)
          .ToDictionary(
            g => g.Key,
            g => g.Select(e => e.ErrorMessage).ToArray()
          )
      ),
      _ => TypedResults.Problem(
        title: "Create failed",
        detail: string.Join("; ", result.Errors),
        statusCode: result.Status == ResultStatus.Conflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest)
    };
  }

  /// <summary>
  /// Maps Result to TypedResults for GetById endpoints that return Ok, NotFound, or ProblemHttpResult
  /// </summary>
  public static Results<Ok<TResponse>, NotFound, ProblemHttpResult> ToGetByIdResult<TValue, TResponse>(
    this Result<TValue> result,
    Func<TValue, TResponse> mapResponse)
  {
    return ToOkOrNotFoundResult(result, mapResponse, "Get");
  }

  /// <summary>
  /// Maps Result to TypedResults for Update endpoints that return Ok, NotFound, or ProblemHttpResult
  /// </summary>
  public static Results<Ok<TResponse>, NotFound, ProblemHttpResult> ToUpdateResult<TValue, TResponse>(
    this Result<TValue> result,
    Func<TValue, TResponse> mapResponse)
  {
    return ToOkOrNotFoundResult(result, mapResponse, "Update");
  }

  /// <summary>
  /// Maps Result to TypedResults for Delete endpoints that return NoContent, NotFound, or ProblemHttpResult
  /// </summary>
  public static Results<NoContent, NotFound, ProblemHttpResult> ToDeleteResult(
    this Result result)
  {
    return result.Status switch
    {
      ResultStatus.Ok => TypedResults.NoContent(),
      ResultStatus.NotFound => TypedResults.NotFound(),
      _ => TypedResults.Problem(
        title: "Delete failed",
        detail: string.Join("; ", result.Errors),
        statusCode: result.Status == ResultStatus.Conflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest)
    };
  }

  /// <summary>
  /// Maps Result to TypedResults for Delete endpoints that may return 409 Conflict
  /// </summary>
  public static Results<NoContent, NotFound, Conflict<Microsoft.AspNetCore.Mvc.ProblemDetails>, ProblemHttpResult> ToDeleteWithConflictResult(
    this Result result)
  {
    return result.Status switch
    {
      ResultStatus.Ok => TypedResults.NoContent(),
      ResultStatus.NotFound => TypedResults.NotFound(),
      ResultStatus.Conflict => TypedResults.Conflict(new Microsoft.AspNetCore.Mvc.ProblemDetails { Detail = result.Errors.FirstOrDefault() }),
      _ => TypedResults.Problem(
        title: "Delete failed",
        detail: string.Join("; ", result.Errors),
        statusCode: result.Status == ResultStatus.Conflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest)
    };
  }

  /// <summary>
  /// Maps non-generic Result to TypedResults for Update endpoints (value built from request, not handler result)
  /// </summary>
  public static Results<Ok<TResponse>, NotFound, ValidationProblem, ProblemHttpResult> ToUpdateResult<TResponse>(
    this Result result,
    Func<TResponse> mapResponse)
  {
    return result.Status switch
    {
      ResultStatus.Ok => TypedResults.Ok(mapResponse()),
      ResultStatus.NotFound => TypedResults.NotFound(),
      ResultStatus.Invalid => TypedResults.ValidationProblem(
        result.ValidationErrors
          .GroupBy(e => e.Identifier ?? string.Empty)
          .ToDictionary(
            g => g.Key,
            g => g.Select(e => e.ErrorMessage).ToArray()
          )),
      _ => TypedResults.Problem(
        title: "Update failed",
        detail: string.Join("; ", result.Errors),
        statusCode: result.Status == ResultStatus.Conflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest)
    };
  }

  /// <summary>
  /// Private helper method for Ok/NotFound result patterns
  /// </summary>
  private static Results<Ok<TResponse>, NotFound, ProblemHttpResult> ToOkOrNotFoundResult<TValue, TResponse>(
    Result<TValue> result,
    Func<TValue, TResponse> mapResponse,
    string operationName)
  {
    return result.Status switch
    {
      ResultStatus.Ok => TypedResults.Ok(mapResponse(result.Value)),
      ResultStatus.NotFound => TypedResults.NotFound(),
      _ => TypedResults.Problem(
        title: $"{operationName} failed",
        detail: string.Join("; ", result.Errors),
        statusCode: result.Status == ResultStatus.Conflict ? StatusCodes.Status409Conflict : StatusCodes.Status400BadRequest)
    };
  }

  /// <summary>
  /// Maps Result to TypedResults for endpoints that return Ok only (like List endpoints)
  /// </summary>
  public static Ok<TResponse> ToOkOnlyResult<TValue, TResponse>(
    this Result<TValue> result,
    Func<TValue, TResponse> mapResponse)
  {
    return TypedResults.Ok(mapResponse(result.Value));
  }
}
