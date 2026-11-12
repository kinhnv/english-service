using EnglishService.Core.ToeicAggregate;

namespace EnglishService.UseCases.Toeic.Part3;

public record DeleteToeicConversationPart3Command(int Id) : ICommand<Result>;

public class DeleteToeicConversationPart3Handler(
    IRepository<ToeicConversationPart3> _repository)
    : ICommandHandler<DeleteToeicConversationPart3Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicConversationPart3Command command, CancellationToken ct)
    {
        var conversation = await _repository.GetByIdAsync(ToeicConversationPart3Id.From(command.Id), ct);
        if (conversation is null)
            return Result.NotFound();

        await _repository.DeleteAsync(conversation, ct);
        return Result.Success();
    }
}
