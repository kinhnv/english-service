using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part2;

public record DeleteToeicQuestionPart2Command(int Id) : ICommand<Result>;

public class DeleteToeicQuestionPart2Handler(IRepository<ToeicQuestionPart2> _repository)
    : ICommandHandler<DeleteToeicQuestionPart2Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicQuestionPart2Command command, CancellationToken ct)
    {
        var entity = await _repository.GetByIdAsync(ToeicQuestionPart2Id.From(command.Id), ct);

        if (entity is null)
            return Result.NotFound();

        await _repository.DeleteAsync(entity, ct);
        return Result.Success();
    }
}
