using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part6;

public record DeleteToeicPassagePart6Command(int Id) : ICommand<Result>;

public class DeleteToeicPassagePart6Handler(
    IRepository<ToeicPassagePart6> _repository)
    : ICommandHandler<DeleteToeicPassagePart6Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicPassagePart6Command command, CancellationToken ct)
    {
        var passage = await _repository.GetByIdAsync(ToeicPassagePart6Id.From(command.Id), ct);
        if (passage is null)
            return Result.NotFound();

        await _repository.DeleteAsync(passage, ct);
        return Result.Success();
    }
}
