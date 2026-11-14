using EnglishService.Core.Common;

namespace EnglishService.Core.ToeicAggregate;

/// <summary>Everything that differs between TOEIC parts, in one place: which fields a part uses, how many questions and
/// answers it has, and how duplicates are recognized on import (idempotency key, same formulas as before the merge).</summary>
public static class ToeicPartRules
{
  public const string Blank = "_____";

  public static int AnswersPerQuestion(ToeicPart part) => part == ToeicPart.Part2 ? 3 : 4;

  public static bool HasAudio(ToeicPart part) => part.Value <= 4;

  /// <summary>Keeps only the fields the part uses (an import or a client may send others).</summary>
  public static ToeicContent Normalize(ToeicPart part, ToeicContent c) => c with
  {
    Title = part == ToeicPart.Part6 ? Trim(c.Title) : null,
    Text = part.Value is 3 or 4 or 6 ? c.Text?.Trim() : null,
    ImageUrl = part == ToeicPart.Part1 ? c.ImageUrl?.Trim() : null,
    AudioUrl = HasAudio(part) ? Trim(c.AudioUrl) : null,
    Explanation = Trim(c.Explanation),
    Passages = part == ToeicPart.Part7 ? c.Passages.Select(p => p with { Title = Trim(p.Title), Text = p.Text.Trim() }).ToList() : [],
    Questions = c.Questions.Select(q => q with
    {
      Text = part.Value is 1 or 6 ? null : q.Text?.Trim(),
      Explanation = Trim(q.Explanation),
      Answers = q.Answers.Select(a => a with { Text = a.Text.Trim() }).ToList(),
    }).ToList(),
  };

  /// <summary>Validation errors of normalized content; empty when valid.</summary>
  public static List<ValidationError> Validate(ToeicPart part, ToeicContent c)
  {
    var errors = new List<ValidationError>();
    void Add(string field, string message) => errors.Add(new ValidationError(field, message, null, ValidationSeverity.Error));

    switch (part.Value)
    {
      case 1:
        if (string.IsNullOrEmpty(c.ImageUrl)) Add("ImageUrl", "Image is required.");
        break;
      case 3 or 4:
        if (string.IsNullOrEmpty(c.Text)) Add("Text", "Transcript text is required.");
        break;
      case 6:
        if (string.IsNullOrEmpty(c.Text) || Occurrences(c.Text, Blank) != 4)
          Add("PassageText", $"Passage text must contain exactly 4 \"{Blank}\" placeholders");
        break;
      case 7:
        if (c.Passages.Count is < 1 or > 3) Add("PassageCount", "PassageCount must be 1, 2, or 3.");
        else if (c.Passages.Any(p => p.Text.Length == 0)) Add("Passages", "Every passage needs its text.");
        break;
    }

    (int Min, int Max) expected = part.Value switch
    {
      1 or 2 or 5 => (1, 1),
      3 or 4 => (3, 3),
      6 => (4, 4),
      _ => c.Passages.Count == 1 ? (2, 4) : (5, 5),
    };
    var passagesOk = part != ToeicPart.Part7 || c.Passages.Count is >= 1 and <= 3; // else the count rule is meaningless
    if (passagesOk && (c.Questions.Count < expected.Min || c.Questions.Count > expected.Max))
      Add("Questions", expected.Min == expected.Max
        ? $"Part {part.Value} needs exactly {expected.Min} question(s)."
        : $"Part {part.Value} with {c.Passages.Count} passage(s) needs {expected.Min}–{expected.Max} questions.");

    var answers = AnswersPerQuestion(part);
    for (var i = 0; i < c.Questions.Count; i++)
    {
      var q = c.Questions[i];
      if (part.Value is not (1 or 6) && string.IsNullOrEmpty(q.Text)) Add($"Questions[{i}].Text", $"Question {i + 1} needs its text.");
      if (q.Answers.Count != answers || q.Answers.Any(a => a.Text.Length == 0))
        Add($"Questions[{i}].Answers", $"Question {i + 1} needs exactly {answers} non-empty answers.");
      else if (q.Answers.Count(a => a.IsCorrect) != 1)
        Add($"Questions[{i}].Answers", $"Question {i + 1} needs exactly 1 correct answer.");
    }
    return errors;
  }

  /// <summary>Recognizes the same item on import. Formulas kept from the per-part model, so keys copied by the
  /// migration still match.</summary>
  public static string IdempotencyKey(ToeicPart part, ToeicContent c)
  {
    static string N(string? s) => (s ?? string.Empty).Trim().ToLowerInvariant();
    string Answers() => string.Join("|", c.Questions.SelectMany(q => q.Answers).Select(a => N(a.Text)).OrderBy(a => a, StringComparer.Ordinal));
    var question = c.Questions.Count > 0 ? c.Questions[0].Text : null;
    return IdempotencyKeyHasher.Compute(part.Value switch
    {
      1 => $"{(c.ImageUrl ?? string.Empty).ToLowerInvariant()}||{(c.AudioUrl ?? string.Empty).ToLowerInvariant()}",
      2 => $"{N(question)}|{Answers()}",
      5 => $"{N(question)}||{Answers()}",
      3 or 4 or 6 => N(c.Text),
      _ => string.Join("|", c.Passages.Select(p => N(p.Text))),
    });
  }

  private static string? Trim(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

  private static int Occurrences(string text, string token)
  {
    var count = 0;
    for (var i = text.IndexOf(token, StringComparison.Ordinal); i >= 0; i = text.IndexOf(token, i + token.Length, StringComparison.Ordinal)) count++;
    return count;
  }
}
