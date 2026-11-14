namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart1Answer : EntityBase<ToeicPart1Answer, ToeicPart1AnswerId>
{
  public ToeicQuestionPart1Id ToeicQuestionPart1Id { get; private set; }
  public string Text { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicPart1Answer(ToeicQuestionPart1Id toeicQuestionPart1Id, string text, bool isCorrect)
  {
    ToeicQuestionPart1Id = toeicQuestionPart1Id;
    Text = text;
    IsCorrect = isCorrect;
  }

  /// <summary>In-place edit: keeps the id that quiz history and scores point to.</summary>
  public void Update(string text, bool isCorrect)
  {
    Text = text;
    IsCorrect = isCorrect;
  }
}
