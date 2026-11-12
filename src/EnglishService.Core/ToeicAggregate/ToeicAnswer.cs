namespace EnglishService.Core.ToeicAggregate;

public class ToeicAnswer : EntityBase<ToeicAnswer, ToeicAnswerId>, IAggregateRoot
{
  public ToeicQuestionPart5Id ToeicQuestionPart5Id { get; private set; }
  public string Text { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicAnswer(ToeicQuestionPart5Id toeicQuestionPart5Id, string text, bool isCorrect)
  {
    ToeicQuestionPart5Id = toeicQuestionPart5Id;
    Text = text;
    IsCorrect = isCorrect;
  }
}
