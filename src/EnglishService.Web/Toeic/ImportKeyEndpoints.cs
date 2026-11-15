using System.Text.Json;
using IResult = Microsoft.AspNetCore.Http.IResult;
using EnglishService.Core.ToeicAggregate;
using EnglishService.UseCases.Toeic;

namespace EnglishService.Web.Toeic;

// One-time import keys: an admin (through the BFF/MCP) asks for a key for one part; a script then posts that part's
// usual import JSON — files included as data URLs — to the anonymous keyed route. The key is deleted with the import,
// so it works once (a rejected import, 4xx, keeps it).

public class CreateImportKeyRequest
{
  /// <summary>TOEIC part 1–7 the key may import.</summary>
  public int Part { get; set; }
}

public record ImportKeyOut(string Key, int Part, DateTime ExpiresAt, string ImportPath);

public static class ToeicImportKeyHttp
{
  public const string Path = "/api/toeic/import-keys";

  private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

  /// <summary>The part's own import endpoint logic, on a body read as that part's import request.</summary>
  public static Task<IResult> Import(IMediator m, ToeicPart part, JsonElement body, CancellationToken ct)
  {
    T Read<T>() where T : new() => body.Deserialize<T>(Json) ?? new T();
    return part.Value switch
    {
      1 => ImportPart1.Run(m, Read<Part1ImportRequest>(), ct),
      2 => ImportPart2.Run(m, Read<Part2ImportRequest>(), ct),
      3 => ImportPart3.Run(m, Read<Part3ImportRequest>(), ct),
      4 => ImportPart4.Run(m, Read<Part4ImportRequest>(), ct),
      5 => ImportPart5.Run(m, Read<Part5ImportRequest>(), ct),
      6 => ImportPart6.Run(m, Read<Part6ImportRequest>(), ct),
      _ => ImportPart7.Run(m, Read<Part7ImportRequest>(), ct),
    };
  }
}

public class CreateImportKey(IToeicImportKeys keys) : Endpoint<CreateImportKeyRequest, IResult>
{
  public override void Configure() { Post(ToeicImportKeyHttp.Path); Tags("Toeic.ImportKeys"); Summary(s => s.Summary = "Create a one-time key for one import of a part (30 min)"); }

  public override async Task<IResult> ExecuteAsync(CreateImportKeyRequest r, CancellationToken ct)
  {
    if (!ToeicPart.TryFromValue(r.Part, out var part))
      return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["Part"] = ["Part must be 1–7."] });
    var (key, expiresAt) = await keys.CreateAsync(part, ct);
    return TypedResults.Ok(new ImportKeyOut(key, part.Value, expiresAt, $"{ToeicImportKeyHttp.Path}/{key}/import"));
  }
}

/// <summary>Anonymous on purpose: the key is the credential. Unknown, used or expired key → 404.</summary>
public class ImportWithKey(IMediator m, IToeicImportKeys keys) : EndpointWithoutRequest<IResult>
{
  public override void Configure()
  {
    Post(ToeicImportKeyHttp.Path + "/{Key}/import");
    AllowAnonymous();
    Tags("Toeic.ImportKeys");
    Summary(s => s.Summary = "Run one import with a one-time key (body = the part's import JSON)");
  }

  public override async Task<IResult> ExecuteAsync(CancellationToken ct)
  {
    JsonElement body;
    try { body = await JsonSerializer.DeserializeAsync<JsonElement>(HttpContext.Request.Body, cancellationToken: ct); }
    catch (JsonException) { return TypedResults.Problem(detail: "Body must be the part's import JSON.", statusCode: StatusCodes.Status400BadRequest); }

    var result = await keys.UseOnceAsync(Route<string>("Key") ?? string.Empty, async part =>
    {
      var r = await ToeicImportKeyHttp.Import(m, part, body, ct);
      return (r, r is IStatusCodeHttpResult { StatusCode: StatusCodes.Status200OK });
    }, ct);
    return result ?? TypedResults.NotFound();
  }
}
