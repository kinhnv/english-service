using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part2;

public record DeleteToeicQuestionPart2Command(int Id) : ICommand<Result>;

public class DeleteToeicQuestionPart2Handler(IRepository<ToeicQuestionPart2> _repository,
    IToeicHistory _history)
    : ICommandHandler<DeleteToeicQuestionPart2Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicQuestionPart2Command command, CancellationToken ct)
    {
        var entity = await _repository.GetByIdAsync(ToeicQuestionPart2Id.From(command.Id), ct);

        if (entity is null)
            return Result.NotFound();

        // Session history points at its questions (FK restrict): refuse with 409 instead of failing on the key.
        if (await _history.AnyAnswerAsync<Part2QuizSessionAnswer>(a => a.ToeicQuestionPart2Id == entity.Id, ct))
            return Result.Conflict(ToeicHistoryErrors.InUse);

        await _repository.DeleteAsync(entity, ct);
        return Result.Success();
    }
}
