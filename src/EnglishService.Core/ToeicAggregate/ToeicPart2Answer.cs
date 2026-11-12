namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart2Answer : EntityBase<ToeicPart2Answer, ToeicPart2AnswerId>
{
  public ToeicQuestionPart2Id ToeicQuestionPart2Id { get; private set; }
  public string Text { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicPart2Answer(ToeicQuestionPart2Id toeicQuestionPart2Id, string text, bool isCorrect)
  {
    ToeicQuestionPart2Id = toeicQuestionPart2Id;
    Text = text;
    IsCorrect = isCorrect;
  }
}
