using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.UserAggregate;
using EnglishService.UseCases.Toeic.Part1;
using EnglishService.UseCases.Toeic.Part2;
using EnglishService.UseCases.Toeic.Part5;
using EnglishService.UseCases.Toeic;

namespace EnglishService.UseCases.Toeic.Sessions;

public record ToeicQuestionPart2WithAnswersDto(
    int Id,
    string? AudioUrl,
    string QuestionText,
    IEnumerable<ToeicPart2AnswerDto> Answers);

public record ToeicSessionAnswerDetailDto(
    ToeicQuestionPart5WithAnswersDto? Question,
    ToeicQuestionPart2WithAnswersDto? Part2Question,
    int? SelectedAnswerId,
    bool IsCorrect,
    string? ImageUrl,
    string? AudioUrl,
    IEnumerable<ToeicPart1AnswerDto>? Part1Answers,
    int? PassageId = null,
    string? PassageTitle = null,
    string? PassageText = null,
    int? QuestionOrderIndex = null,
    string? QuestionExplanation = null,
    string? CorrectAnswerText = null,
    int? CurrentScore = null,
    IEnumerable<KnowledgeTopicRefDto>? KnowledgeTopics = null);

public record ToeicSessionDetailDto(
    int Id,
    DateTime StartedAt,
    int TotalQuestions,
    int CorrectCount,
    string Part,
    IEnumerable<QuestionTagRefDto> Tags,
    IEnumerable<ToeicSessionAnswerDetailDto> Answers);

public record GetToeicSessionQuery(int Id) : IQuery<Result<ToeicSessionDetailDto>>;

public class GetToeicSessionHandler(
    IReadRepository<ToeicSession> _repository,
    IReadRepository<UserToeicPart6QuestionScore> _scoreRepository,
    IReadRepository<UserToeicPart7QuestionScore> _part7ScoreRepository,
    IReadRepository<UserToeicPart4QuestionScore> _part4ScoreRepository)
    : IQueryHandler<GetToeicSessionQuery, Result<ToeicSessionDetailDto>>
{
    public async ValueTask<Result<ToeicSessionDetailDto>> Handle(
        GetToeicSessionQuery query, CancellationToken ct)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetToeicSessionByIdSpec(ToeicSessionId.From(query.Id)), ct);

        if (entity is null)
            return Result.NotFound();

        IEnumerable<ToeicSessionAnswerDetailDto> answers;

        if (entity.Part == ToeicPart.Part1)
        {
            answers = entity.Part1Answers.Select(a => new ToeicSessionAnswerDetailDto(
                null,
                null,
                a.SelectedAnswerId?.Value,
                a.IsCorrect,
                a.Question!.ImageUrl,
                a.Question!.AudioUrl,
                a.Question!.Answers.Select(ans => new ToeicPart1AnswerDto(ans.Id.Value, ans.Text, ans.IsCorrect)),
                QuestionExplanation: a.Question!.Explanation,
                KnowledgeTopics: a.Question!.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))));
        }
        else if (entity.Part == ToeicPart.Part2)
        {
            answers = entity.Part2Answers.Select(a => new ToeicSessionAnswerDetailDto(
                null,
                new ToeicQuestionPart2WithAnswersDto(
                    a.Question!.Id.Value,
                    a.Question.AudioUrl,
                    a.Question.QuestionText,
                    a.Question.Answers.Select(ans => new ToeicPart2AnswerDto(ans.Id.Value, ans.Text, ans.IsCorrect))),
                a.SelectedAnswerId?.Value,
                a.IsCorrect,
                null,
                null,
                null,
                KnowledgeTopics: a.Question!.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))));
        }
        else if (entity.Part == ToeicPart.Part3)
        {
            answers = entity.Part3Answers.Select(a => new ToeicSessionAnswerDetailDto(
                null,
                null,
                a.SelectedAnswerId?.Value,
                a.IsCorrect,
                null,
                null,
                null,
                KnowledgeTopics: a.Question!.Conversation!.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))));
        }
        else if (entity.Part == ToeicPart.Part6)
        {
            var questionIds = entity.Part6Answers.Select(a => a.ToeicQuestionPart6Id).ToList();
            var scores = await _scoreRepository.ListAsync(
                new UserToeicPart6QuestionScoresByUserAndQuestionsSpec(entity.UserId, questionIds), ct);
            var scoreMap = scores.ToDictionary(s => s.ToeicQuestionPart6Id, s => s.Score);

            answers = entity.Part6Answers.Select(a => new ToeicSessionAnswerDetailDto(
                null,
                null,
                a.SelectedAnswerId?.Value,
                a.IsCorrect,
                null,
                null,
                null,
                a.Question!.Passage!.Id.Value,
                a.Question.Passage.PassageTitle,
                a.Question.Passage.PassageText,
                a.Question.OrderIndex,
                a.Question.Explanation,
                a.Question.Answers.FirstOrDefault(x => x.IsCorrect)?.Text,
                scoreMap.GetValueOrDefault(a.ToeicQuestionPart6Id),
                KnowledgeTopics: a.Question!.Passage!.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))));
        }
        else if (entity.Part == ToeicPart.Part7)
        {
            var questionIds = entity.Part7Answers.Select(a => a.ToeicQuestionPart7Id).ToList();
            var scores = await _part7ScoreRepository.ListAsync(
                new UserToeicPart7QuestionScoresByUserAndQuestionsSpec(entity.UserId, questionIds), ct);
            var scoreMap = scores.ToDictionary(s => s.ToeicQuestionPart7Id, s => s.Score);

            answers = entity.Part7Answers.Select(a => new ToeicSessionAnswerDetailDto(
                null,
                null,
                a.SelectedAnswerId?.Value,
                a.IsCorrect,
                null,
                null,
                null,
                a.Question!.PassageSet!.Id.Value,
                a.Question.PassageSet.Passages.OrderBy(p => p.OrderIndex).FirstOrDefault()?.PassageTitle,
                string.Join("\n\n", a.Question.PassageSet.Passages.OrderBy(p => p.OrderIndex).Select(p => p.PassageText)),
                a.Question.OrderIndex,
                a.Question.Explanation,
                a.Question.Answers.FirstOrDefault(x => x.IsCorrect)?.Text,
                scoreMap.GetValueOrDefault(a.ToeicQuestionPart7Id),
                KnowledgeTopics: a.Question!.PassageSet!.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))));
        }
        else if (entity.Part == ToeicPart.Part4)
        {
            var questionIds = entity.Part4Answers.Select(a => a.ToeicQuestionPart4Id).ToList();
            var scores = await _part4ScoreRepository.ListAsync(
                new UserToeicPart4QuestionScoresByUserAndQuestionsSpec(entity.UserId, questionIds), ct);
            var scoreMap = scores.ToDictionary(s => s.ToeicQuestionPart4Id, s => s.Score);

            answers = entity.Part4Answers.Select(a => new ToeicSessionAnswerDetailDto(
                null,
                null,
                a.SelectedAnswerId?.Value,
                a.IsCorrect,
                null,
                null,
                null,
                a.Question!.Talk!.Id.Value,
                null,
                a.Question.Talk.TalkText,
                a.Question.OrderIndex,
                a.Question.Explanation,
                a.Question.Answers.FirstOrDefault(x => x.IsCorrect)?.Text,
                scoreMap.GetValueOrDefault(a.ToeicQuestionPart4Id),
                KnowledgeTopics: a.Question!.Talk!.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))));
        }
        else
        {
            answers = entity.Answers.Select(a => new ToeicSessionAnswerDetailDto(
                new ToeicQuestionPart5WithAnswersDto(
                    a.Question!.Id.Value,
                    a.Question.Text,
                    a.Question.Explanation,
                    a.Question.ToeicQuestionPart5Tags.Select(qt => new QuestionTagRefDto(qt.Tag!.Id.Value, qt.Tag!.Name)),
                    a.Question.Answers.Select(ans => new ToeicAnswerDto(ans.Id.Value, ans.Text, ans.IsCorrect)),
                    []),
                null,
                a.SelectedAnswerId?.Value,
                a.IsCorrect,
                null,
                null,
                null,
                KnowledgeTopics: a.Question!.KnowledgeLinks.Select(k => new KnowledgeTopicRefDto(k.KnowledgeTopic!.Id.Value, k.KnowledgeTopic.Title))));
        }

        var dto = new ToeicSessionDetailDto(
            entity.Id.Value,
            entity.StartedAt,
            entity.TotalQuestions,
            entity.CorrectCount,
            entity.Part.Name.ToLowerInvariant(),
            entity.ToeicSessionTags.Select(t => new QuestionTagRefDto(t.Tag!.Id.Value, t.Tag!.Name)),
            answers);

        return Result.Success(dto);
    }
}
