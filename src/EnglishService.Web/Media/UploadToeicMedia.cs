using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using EnglishService.UseCases.Media;

namespace EnglishService.Web.Media;

/// <summary>Moved from MyAssistant (same route and rules): part 1 image or audio, parts 2–4 audio.</summary>
public record UploadToeicMediaRequest
{
  public IFormFile File { get; set; } = null!;
  public string MediaType { get; set; } = string.Empty;
  public string Part { get; set; } = "part1";
}

public record UploadToeicMediaResponse(string Url);

public class UploadToeicMediaValidator : Validator<UploadToeicMediaRequest>
{
  private static readonly string[] Audio = ["audio/mpeg", "audio/mp4", "audio/wav", "audio/ogg"];
  private static readonly string[] Image = ["image/png", "image/jpeg", "image/webp"];

  public UploadToeicMediaValidator()
  {
    RuleFor(x => x.Part)
      .Must(p => p is "part1" or "part2" or "part3" or "part4")
      .WithMessage("Part must be 'part1', 'part2', 'part3', or 'part4'");

    When(x => x.Part == "part1", () =>
      RuleFor(x => x.MediaType).Must(mt => mt is "audio" or "image").WithMessage("MediaType must be 'audio' or 'image'"));

    When(x => x.Part != "part1" || x.MediaType == "audio", () =>
      RuleFor(x => x.File).NotNull()
        .Must(f => f.Length > 0 && f.Length <= 20 * 1024 * 1024).WithMessage("Audio file must be ≤ 20MB")
        .Must(f => Audio.Contains(f.ContentType)).WithMessage("Audio file must be MP3, MP4, WAV, or OGG"));

    When(x => x.Part == "part1" && x.MediaType == "image", () =>
      RuleFor(x => x.File).NotNull()
        .Must(f => f.Length > 0 && f.Length <= 5 * 1024 * 1024).WithMessage("Image file must be ≤ 5MB")
        .Must(f => Image.Contains(f.ContentType)).WithMessage("Image file must be PNG, JPEG, or WebP"));
  }
}

public class UploadToeicMedia(IMediator mediator, IConfiguration config)
  : Endpoint<UploadToeicMediaRequest, Results<Created<UploadToeicMediaResponse>, BadRequest<string>>>
{
  public override void Configure()
  {
    Post("/api/toeic/media/upload");
    Tags("Toeic.Media");
    AllowFileUploads();
    Summary(s => s.Summary = "Upload a TOEIC image or audio file (multipart)");
  }

  public override async Task<Results<Created<UploadToeicMediaResponse>, BadRequest<string>>> ExecuteAsync(UploadToeicMediaRequest req, CancellationToken ct)
  {
    var mediaType = req.Part == "part1" ? req.MediaType : "audio";
    var result = await mediator.Send(
      new UploadMediaCommand(req.File.OpenReadStream(), req.File.FileName, req.File.ContentType, mediaType, req.Part), ct);
    if (!result.IsSuccess)
      return TypedResults.BadRequest(string.Join("; ", result.Errors));

    var url = $"{(config["MediaStorage:PublicBaseUrl"] ?? string.Empty).TrimEnd('/')}/api/media/{result.Value}";
    return TypedResults.Created(url, new UploadToeicMediaResponse(url));
  }
}
