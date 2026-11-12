namespace EnglishService.Core.ToeicAggregate;

public class Part1ToeicSessionAnswer
{
  public int Id { get; private set; }
  public ToeicSessionId ToeicSessionId { get; private set; }
  public ToeicQuestionPart1Id ToeicQuestionPart1Id { get; private set; }
  public ToeicPart1AnswerId? SelectedAnswerId { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicQuestionPart1? Question { get; private set; }
  public ToeicPart1Answer? SelectedAnswer { get; private set; }

  public Part1ToeicSessionAnswer(ToeicSessionId toeicSessionId, ToeicQuestionPart1Id toeicQuestionPart1Id, ToeicPart1AnswerId? selectedAnswerId, bool isCorrect)
  {
    ToeicSessionId = toeicSessionId;
    ToeicQuestionPart1Id = toeicQuestionPart1Id;
    SelectedAnswerId = selectedAnswerId;
    IsCorrect = isCorrect;
  }
}
