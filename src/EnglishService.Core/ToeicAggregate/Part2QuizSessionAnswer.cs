namespace EnglishService.Core.ToeicAggregate;

public class Part2QuizSessionAnswer
{
  public int Id { get; private set; }
  public ToeicSessionId ToeicSessionId { get; private set; }
  public ToeicQuestionPart2Id ToeicQuestionPart2Id { get; private set; }
  public ToeicPart2AnswerId? SelectedAnswerId { get; private set; }
  public bool IsCorrect { get; private set; }

  public ToeicQuestionPart2? Question { get; private set; }
  public ToeicPart2Answer? SelectedAnswer { get; private set; }

  public Part2QuizSessionAnswer(ToeicSessionId toeicSessionId, ToeicQuestionPart2Id toeicQuestionPart2Id, ToeicPart2AnswerId? selectedAnswerId, bool isCorrect)
  {
    ToeicSessionId = toeicSessionId;
    ToeicQuestionPart2Id = toeicQuestionPart2Id;
    SelectedAnswerId = selectedAnswerId;
    IsCorrect = isCorrect;
  }
}
