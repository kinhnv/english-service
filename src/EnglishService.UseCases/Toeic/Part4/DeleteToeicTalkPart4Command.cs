using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part4;

public record DeleteToeicTalkPart4Command(int Id) : ICommand<Result>;

public class DeleteToeicTalkPart4Handler(
    IRepository<ToeicTalkPart4> _repository,
    IToeicHistory _history)
    : ICommandHandler<DeleteToeicTalkPart4Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicTalkPart4Command command, CancellationToken ct)
    {
        var talk = await _repository.GetByIdAsync(ToeicTalkPart4Id.From(command.Id), ct);
        if (talk is null)
            return Result.NotFound();

        // Session history points at its questions (FK restrict): refuse with 409 instead of failing on the key.
        if (await _history.AnyAnswerAsync<Part4QuizSessionAnswer>(a => a.Question!.ToeicTalkPart4Id == talk.Id, ct))
            return Result.Conflict(ToeicHistoryErrors.InUse);

        await _repository.DeleteAsync(talk, ct);
        return Result.Success();
    }
}
