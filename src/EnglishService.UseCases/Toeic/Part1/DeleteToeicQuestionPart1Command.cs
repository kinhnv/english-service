using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;

namespace EnglishService.UseCases.Toeic.Part1;

public record DeleteToeicQuestionPart1Command(int Id) : ICommand<Result>;

public class DeleteToeicQuestionPart1Handler(
    IRepository<ToeicQuestionPart1> _repository,
    IReadRepository<ToeicSession> _sessionRepository)
    : ICommandHandler<DeleteToeicQuestionPart1Command, Result>
{
    public async ValueTask<Result> Handle(DeleteToeicQuestionPart1Command command, CancellationToken ct)
    {
        var questionId = ToeicQuestionPart1Id.From(command.Id);

        var hasSessions = await _sessionRepository.AnyAsync(
            new ToeicSessionsByPart1QuestionIdSpec(questionId), ct);

        if (hasSessions)
            return Result.Conflict("Question is in use by sessions");

        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicQuestionPart1ByIdSpec(questionId), ct);

        if (entity is null)
            return Result.NotFound();

        await _repository.DeleteAsync(entity, ct);
        return Result.Success();
    }
}
