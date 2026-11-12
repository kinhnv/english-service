using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part4;

public record DeleteToeicTalkPart4Command(int Id) : ICommand<Result>;

public class DeleteToeicTalkPart4Handler(
    IRepository<ToeicTalkPart4> _repository)
    : ICommandHandler<DeleteToeicTalkPart4Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicTalkPart4Command command, CancellationToken ct)
    {
        var talk = await _repository.GetByIdAsync(ToeicTalkPart4Id.From(command.Id), ct);
        if (talk is null)
            return Result.NotFound();

        await _repository.DeleteAsync(talk, ct);
        return Result.Success();
    }
}
