using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part5;

public record DeleteToeicQuestionPart5Command(int Id) : ICommand<Result>;

public class DeleteToeicQuestionPart5Handler(
    IRepository<ToeicQuestionPart5> _repository,
    IToeicHistory _history)
    : ICommandHandler<DeleteToeicQuestionPart5Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicQuestionPart5Command command, CancellationToken ct)
    {
        var question = await _repository.GetByIdAsync(ToeicQuestionPart5Id.From(command.Id), ct);
        if (question is null)
            return Result.NotFound();

        // Session history points at its questions (FK restrict): refuse with 409 instead of failing on the key.
        if (await _history.AnyAnswerAsync<ToeicSessionAnswer>(a => a.ToeicQuestionPart5Id == question.Id, ct))
            return Result.Conflict(ToeicHistoryErrors.InUse);

        await _repository.DeleteAsync(question, ct);
        return Result.Success();
    }
}
