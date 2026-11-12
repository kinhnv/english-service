namespace EnglishService.Core.ToeicAggregate;

public class ToeicSessionAnswer
{
  public int Id { get; private set; }
  public ToeicSessionId ToeicSessionId { get; private set; }
  public ToeicQuestionPart5Id ToeicQuestionPart5Id { get; private set; }
  public ToeicAnswerId? SelectedAnswerId { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicSession? Session { get; private set; }
  public ToeicQuestionPart5? Question { get; private set; }

  public ToeicSessionAnswer(ToeicQuestionPart5Id toeicQuestionPart5Id, ToeicAnswerId? selectedAnswerId, bool isCorrect)
  {
    ToeicQuestionPart5Id = toeicQuestionPart5Id;
    SelectedAnswerId = selectedAnswerId;
    IsCorrect = isCorrect;
  }
}
