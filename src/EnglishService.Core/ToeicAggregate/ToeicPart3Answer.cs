namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart3Answer : EntityBase<ToeicPart3Answer, ToeicPart3AnswerId>
{
    public ToeicQuestionPart3Id ToeicQuestionPart3Id { get; private set; }
    public string Text { get; private set; } = null!;
    public bool IsCorrect { get; private set; }

    public ToeicQuestionPart3? Question { get; private set; }

    private ToeicPart3Answer() { }

    public ToeicPart3Answer(ToeicQuestionPart3Id questionId, string text, bool isCorrect)
    {
        ToeicQuestionPart3Id = questionId;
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
