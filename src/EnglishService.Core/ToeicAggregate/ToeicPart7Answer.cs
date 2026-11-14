namespace EnglishService.Core.ToeicAggregate;

public class ToeicPart7Answer : EntityBase<ToeicPart7Answer, ToeicPart7AnswerId>
{
    public ToeicQuestionPart7Id ToeicQuestionPart7Id { get; private set; }
    public string Text { get; private set; } = null!;
    public bool IsCorrect { get; private set; }

    public ToeicQuestionPart7? Question { get; private set; }

    private ToeicPart7Answer() { }

    public ToeicPart7Answer(ToeicQuestionPart7Id questionId, string text, bool isCorrect)
    {
        ToeicQuestionPart7Id = questionId;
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
