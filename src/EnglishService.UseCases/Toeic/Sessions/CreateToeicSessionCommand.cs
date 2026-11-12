using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.ToeicAggregate.Specifications;
using EnglishService.Core.UserAggregate;

namespace EnglishService.UseCases.Toeic.Sessions;

public record SessionAnswerInput(int QuestionId, int? SelectedAnswerId);

public record CreateToeicSessionCommand(int[] TagIds, IEnumerable<SessionAnswerInput> Answers, string Part = "part5")
    : ICommand<Result<ToeicSessionId>>;

public class CreateToeicSessionHandler(
    IRepository<ToeicQuestionPart5> _questionRepo,
    IRepository<ToeicSession> _sessionRepo,
    IRepository<ToeicQuestionPart1> _part1QuestionRepo,
    IRepository<UserToeicPart1QuestionScore> _part1ScoreRepo,
    IRepository<ToeicQuestionPart2> _part2QuestionRepo,
    IRepository<UserToeicPart2QuestionScore> _part2ScoreRepo,
    IRepository<ToeicPassagePart6> _part6PassageRepo,
    IRepository<UserToeicPart6QuestionScore> _part6ScoreRepo,
    IRepository<ToeicPassageSetPart7> _part7SetRepo,
    IRepository<UserToeicPart7QuestionScore> _part7ScoreRepo,
    IRepository<ToeicTalkPart4> _part4TalkRepo,
    IRepository<UserToeicPart4QuestionScore> _part4ScoreRepo,
    IRepository<ToeicConversationPart3> _part3ConversationRepo,
    IRepository<UserToeicPart3QuestionScore> _part3ScoreRepo)
  : ICommandHandler<CreateToeicSessionCommand, Result<ToeicSessionId>>
{
    public async ValueTask<Result<ToeicSessionId>> Handle(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var toeicPart = ToeicPart.TryFromName(command.Part, true, out var p) ? p : ToeicPart.Part5;

        if (toeicPart == ToeicPart.Part5)
        {
            return await HandlePart5(command, ct);
        }

        if (toeicPart == ToeicPart.Part2)
        {
            return await HandlePart2(command, ct);
        }

        if (toeicPart == ToeicPart.Part6)
        {
            return await HandlePart6(command, ct);
        }

        if (toeicPart == ToeicPart.Part4)
        {
            return await HandlePart4(command, ct);
        }

        if (toeicPart == ToeicPart.Part3)
        {
            return await HandlePart3(command, ct);
        }

        if (toeicPart == ToeicPart.Part7)
        {
            return await HandlePart7(command, ct);
        }

        return await HandlePart1(command, ct);
    }

    private async ValueTask<Result<ToeicSessionId>> HandlePart5(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var questionIds = command.Answers
            .Select(a => a.QuestionId)
            .Distinct()
            .Select(ToeicQuestionPart5Id.From)
            .ToList();

        var questions = await _questionRepo.ListAsync(
            new ToeicQuestionPart5sByIdsSpec(questionIds), ct);

        var correctAnswerMap = questions
            .SelectMany(q => q.Answers)
            .Where(a => a.IsCorrect)
            .ToDictionary(a => a.ToeicQuestionPart5Id.Value, a => a.Id);

        var answerResults = command.Answers.Select(a =>
        {
            var isCorrect = a.SelectedAnswerId.HasValue
                && correctAnswerMap.TryGetValue(a.QuestionId, out var correctId)
                && a.SelectedAnswerId.Value == correctId.Value;

            return (
                QuestionId: ToeicQuestionPart5Id.From(a.QuestionId),
                SelectedAnswerId: a.SelectedAnswerId.HasValue
                    ? ToeicAnswerId.From(a.SelectedAnswerId.Value)
                    : (ToeicAnswerId?)null,
                IsCorrect: isCorrect
            );
        }).ToList();

        var correctCount = answerResults.Count(a => a.IsCorrect);
        var session = new ToeicSession(UserId.From(1), command.Answers.Count(), correctCount, ToeicPart.Part5);

        foreach (var answer in answerResults)
        {
            session.Answers.Add(new ToeicSessionAnswer(
                answer.QuestionId, answer.SelectedAnswerId, answer.IsCorrect));
        }

        foreach (var tagId in command.TagIds)
        {
            session.ToeicSessionTags.Add(new ToeicSessionTag(
                TagId.From(tagId)));
        }

        await _sessionRepo.AddAsync(session, ct);
        return session.Id;
    }

    private async ValueTask<Result<ToeicSessionId>> HandlePart2(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var questionIds = command.Answers
            .Select(a => a.QuestionId)
            .Distinct()
            .Select(ToeicQuestionPart2Id.From)
            .ToList();

        var questions = await _part2QuestionRepo.ListAsync(
            new ToeicQuestionPart2sByIdsSpec(questionIds), ct);

        var correctAnswerMap = questions
            .SelectMany(q => q.Answers)
            .Where(a => a.IsCorrect)
            .ToDictionary(a => a.ToeicQuestionPart2Id.Value, a => a.Id);

        var answerResults = command.Answers.Select(a =>
        {
            var isCorrect = a.SelectedAnswerId.HasValue
                && correctAnswerMap.TryGetValue(a.QuestionId, out var correctId)
                && a.SelectedAnswerId.Value == correctId.Value;

            return (
                QuestionId: ToeicQuestionPart2Id.From(a.QuestionId),
                SelectedAnswerId: a.SelectedAnswerId.HasValue
                    ? ToeicPart2AnswerId.From(a.SelectedAnswerId.Value)
                    : (ToeicPart2AnswerId?)null,
                IsCorrect: isCorrect
            );
        }).ToList();

        var correctCount = answerResults.Count(a => a.IsCorrect);
        var userId = UserId.From(1);
        var session = new ToeicSession(userId, command.Answers.Count(), correctCount, ToeicPart.Part2);

        foreach (var answer in answerResults)
        {
            session.Part2Answers.Add(new Part2QuizSessionAnswer(
                session.Id, answer.QuestionId, answer.SelectedAnswerId, answer.IsCorrect));
        }

        foreach (var tagId in command.TagIds)
        {
            session.ToeicSessionTags.Add(new ToeicSessionTag(
                TagId.From(tagId)));
        }

        foreach (var answer in answerResults.Where(a => a.SelectedAnswerId.HasValue))
        {
            var spec = new UserToeicPart2QuestionScoreByUserAndQuestionSpec(userId, answer.QuestionId);
            var score = await _part2ScoreRepo.FirstOrDefaultAsync(spec, ct);
            if (score is null)
            {
                score = new UserToeicPart2QuestionScore(userId, answer.QuestionId);
                score.AddScore(answer.IsCorrect);
                await _part2ScoreRepo.AddAsync(score, ct);
            }
            else
            {
                score.AddScore(answer.IsCorrect);
                await _part2ScoreRepo.UpdateAsync(score, ct);
            }
        }

        await _sessionRepo.AddAsync(session, ct);
        return session.Id;
    }

    private async ValueTask<Result<ToeicSessionId>> HandlePart1(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var questionIds = command.Answers
            .Select(a => a.QuestionId)
            .Distinct()
            .Select(ToeicQuestionPart1Id.From)
            .ToList();

        var questions = await _part1QuestionRepo.ListAsync(
            new ToeicQuestionPart1sByIdsSpec(questionIds), ct);

        var correctAnswerMap = questions
            .SelectMany(q => q.Answers)
            .Where(a => a.IsCorrect)
            .ToDictionary(a => a.ToeicQuestionPart1Id.Value, a => a.Id);

        var answerResults = command.Answers.Select(a =>
        {
            var isCorrect = a.SelectedAnswerId.HasValue
                && correctAnswerMap.TryGetValue(a.QuestionId, out var correctId)
                && a.SelectedAnswerId.Value == correctId.Value;

            return (
                QuestionId: ToeicQuestionPart1Id.From(a.QuestionId),
                SelectedAnswerId: a.SelectedAnswerId.HasValue
                    ? ToeicPart1AnswerId.From(a.SelectedAnswerId.Value)
                    : (ToeicPart1AnswerId?)null,
                IsCorrect: isCorrect
            );
        }).ToList();

        var correctCount = answerResults.Count(a => a.IsCorrect);
        var userId = UserId.From(1);
        var session = new ToeicSession(userId, command.Answers.Count(), correctCount, ToeicPart.Part1);

        foreach (var answer in answerResults)
        {
            session.Part1Answers.Add(new Part1ToeicSessionAnswer(
                session.Id, answer.QuestionId, answer.SelectedAnswerId, answer.IsCorrect));
        }

        foreach (var tagId in command.TagIds)
        {
            session.ToeicSessionTags.Add(new ToeicSessionTag(
                TagId.From(tagId)));
        }

        foreach (var answer in answerResults.Where(a => a.SelectedAnswerId.HasValue))
        {
            var spec = new UserToeicPart1QuestionScoreByUserAndQuestionSpec(userId, answer.QuestionId);
            var score = await _part1ScoreRepo.FirstOrDefaultAsync(spec, ct);
            if (score is null)
            {
                score = new UserToeicPart1QuestionScore(userId, answer.QuestionId);
                score.AddScore(answer.IsCorrect);
                await _part1ScoreRepo.AddAsync(score, ct);
            }
            else
            {
                score.AddScore(answer.IsCorrect);
                await _part1ScoreRepo.UpdateAsync(score, ct);
            }
        }

        await _sessionRepo.AddAsync(session, ct);
        return session.Id;
    }

    private async ValueTask<Result<ToeicSessionId>> HandlePart6(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var questionIds = command.Answers
            .Select(a => a.QuestionId)
            .Distinct()
            .Select(ToeicQuestionPart6Id.From)
            .ToList();

        var passages = await _part6PassageRepo.ListAsync(
            new ToeicPassagePart6sByQuestionIdsSpec(questionIds), ct);

        var correctAnswerMap = passages
            .SelectMany(p => p.Questions)
            .SelectMany(q => q.Answers)
            .Where(a => a.IsCorrect)
            .ToDictionary(a => a.ToeicQuestionPart6Id.Value, a => a.Id.Value);

        var answerResults = command.Answers.Select(a =>
        {
            var isCorrect = a.SelectedAnswerId.HasValue
                && correctAnswerMap.TryGetValue(a.QuestionId, out var correctId)
                && a.SelectedAnswerId.Value == correctId;

            return (
                QuestionId: ToeicQuestionPart6Id.From(a.QuestionId),
                SelectedAnswerId: a.SelectedAnswerId.HasValue
                    ? ToeicPart6AnswerId.From(a.SelectedAnswerId.Value)
                    : (ToeicPart6AnswerId?)null,
                IsCorrect: isCorrect
            );
        }).ToList();

        var correctCount = answerResults.Count(a => a.IsCorrect);
        var userId = UserId.From(1);
        var session = new ToeicSession(userId, command.Answers.Count(), correctCount, ToeicPart.Part6);

        foreach (var answer in answerResults)
        {
            session.Part6Answers.Add(new Part6QuizSessionAnswer(
                session.Id, answer.QuestionId, answer.SelectedAnswerId, answer.IsCorrect));
        }

        foreach (var tagId in command.TagIds)
        {
            session.ToeicSessionTags.Add(new ToeicSessionTag(
                TagId.From(tagId)));
        }

        foreach (var answer in answerResults.Where(a => a.SelectedAnswerId.HasValue))
        {
            var spec = new UserToeicPart6QuestionScoreByUserAndQuestionSpec(userId, answer.QuestionId);
            var score = await _part6ScoreRepo.FirstOrDefaultAsync(spec, ct);
            if (score is null)
            {
                score = new UserToeicPart6QuestionScore(userId, answer.QuestionId);
                score.AddScore(answer.IsCorrect);
                await _part6ScoreRepo.AddAsync(score, ct);
            }
            else
            {
                score.AddScore(answer.IsCorrect);
                await _part6ScoreRepo.UpdateAsync(score, ct);
            }
        }

        await _sessionRepo.AddAsync(session, ct);
        return session.Id;
    }

    private async ValueTask<Result<ToeicSessionId>> HandlePart4(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var questionIds = command.Answers
            .Select(a => a.QuestionId)
            .Distinct()
            .Select(ToeicQuestionPart4Id.From)
            .ToList();

        var talks = await _part4TalkRepo.ListAsync(
            new ToeicTalkPart4sByQuestionIdsSpec(questionIds), ct);

        var correctAnswerMap = talks
            .SelectMany(t => t.Questions)
            .SelectMany(q => q.Answers)
            .Where(a => a.IsCorrect)
            .ToDictionary(a => a.ToeicQuestionPart4Id.Value, a => a.Id.Value);

        var answerResults = command.Answers.Select(a =>
        {
            var isCorrect = a.SelectedAnswerId.HasValue
                && correctAnswerMap.TryGetValue(a.QuestionId, out var correctId)
                && a.SelectedAnswerId.Value == correctId;

            return (
                QuestionId: ToeicQuestionPart4Id.From(a.QuestionId),
                SelectedAnswerId: a.SelectedAnswerId.HasValue
                    ? ToeicPart4AnswerId.From(a.SelectedAnswerId.Value)
                    : (ToeicPart4AnswerId?)null,
                IsCorrect: isCorrect
            );
        }).ToList();

        var correctCount = answerResults.Count(a => a.IsCorrect);
        var userId = UserId.From(1);
        var session = new ToeicSession(userId, command.Answers.Count(), correctCount, ToeicPart.Part4);

        foreach (var answer in answerResults)
        {
            session.Part4Answers.Add(new Part4QuizSessionAnswer(
                session.Id, answer.QuestionId, answer.SelectedAnswerId, answer.IsCorrect));
        }

        foreach (var tagId in command.TagIds)
        {
            session.ToeicSessionTags.Add(new ToeicSessionTag(
                TagId.From(tagId)));
        }

        foreach (var answer in answerResults.Where(a => a.SelectedAnswerId.HasValue))
        {
            var spec = new UserToeicPart4QuestionScoreByUserAndQuestionSpec(userId, answer.QuestionId);
            var score = await _part4ScoreRepo.FirstOrDefaultAsync(spec, ct);
            if (score is null)
            {
                score = new UserToeicPart4QuestionScore(userId, answer.QuestionId);
                score.AddScore(answer.IsCorrect);
                await _part4ScoreRepo.AddAsync(score, ct);
            }
            else
            {
                score.AddScore(answer.IsCorrect);
                await _part4ScoreRepo.UpdateAsync(score, ct);
            }
        }

        await _sessionRepo.AddAsync(session, ct);
        return session.Id;
    }

    private async ValueTask<Result<ToeicSessionId>> HandlePart3(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var questionIds = command.Answers
            .Select(a => a.QuestionId)
            .Distinct()
            .Select(ToeicQuestionPart3Id.From)
            .ToList();

        var conversations = await _part3ConversationRepo.ListAsync(
            new ToeicConversationPart3sByQuestionIdsSpec(questionIds), ct);

        var correctAnswerMap = conversations
            .SelectMany(c => c.Questions)
            .SelectMany(q => q.Answers)
            .Where(a => a.IsCorrect)
            .ToDictionary(a => a.ToeicQuestionPart3Id.Value, a => a.Id.Value);

        var answerResults = command.Answers.Select(a =>
        {
            var isCorrect = a.SelectedAnswerId.HasValue
                && correctAnswerMap.TryGetValue(a.QuestionId, out var correctId)
                && a.SelectedAnswerId.Value == correctId;

            return (
                QuestionId: ToeicQuestionPart3Id.From(a.QuestionId),
                SelectedAnswerId: a.SelectedAnswerId.HasValue
                    ? ToeicPart3AnswerId.From(a.SelectedAnswerId.Value)
                    : (ToeicPart3AnswerId?)null,
                IsCorrect: isCorrect
            );
        }).ToList();

        var correctCount = answerResults.Count(a => a.IsCorrect);
        var userId = UserId.From(1);
        var session = new ToeicSession(userId, command.Answers.Count(), correctCount, ToeicPart.Part3);

        foreach (var answer in answerResults)
        {
            session.Part3Answers.Add(new Part3QuizSessionAnswer(
                session.Id, answer.QuestionId, answer.SelectedAnswerId, answer.IsCorrect));
        }

        foreach (var tagId in command.TagIds)
        {
            session.ToeicSessionTags.Add(new ToeicSessionTag(
                TagId.From(tagId)));
        }

        foreach (var answer in answerResults.Where(a => a.SelectedAnswerId.HasValue))
        {
            var spec = new UserToeicPart3QuestionScoreByUserAndQuestionSpec(userId, answer.QuestionId);
            var score = await _part3ScoreRepo.FirstOrDefaultAsync(spec, ct);
            if (score is null)
            {
                score = new UserToeicPart3QuestionScore(userId, answer.QuestionId);
                score.AddScore(answer.IsCorrect);
                await _part3ScoreRepo.AddAsync(score, ct);
            }
            else
            {
                score.AddScore(answer.IsCorrect);
                await _part3ScoreRepo.UpdateAsync(score, ct);
            }
        }

        await _sessionRepo.AddAsync(session, ct);
        return session.Id;
    }

    private async ValueTask<Result<ToeicSessionId>> HandlePart7(
        CreateToeicSessionCommand command, CancellationToken ct)
    {
        var questionIds = command.Answers
            .Select(a => a.QuestionId)
            .Distinct()
            .Select(ToeicQuestionPart7Id.From)
            .ToList();

        var sets = await _part7SetRepo.ListAsync(
            new ToeicPassageSetPart7sByQuestionIdsSpec(questionIds), ct);

        var correctAnswerMap = sets
            .SelectMany(s => s.Questions)
            .SelectMany(q => q.Answers)
            .Where(a => a.IsCorrect)
            .ToDictionary(a => a.ToeicQuestionPart7Id.Value, a => a.Id.Value);

        var answerResults = command.Answers.Select(a =>
        {
            var isCorrect = a.SelectedAnswerId.HasValue
                && correctAnswerMap.TryGetValue(a.QuestionId, out var correctId)
                && a.SelectedAnswerId.Value == correctId;

            return (
                QuestionId: ToeicQuestionPart7Id.From(a.QuestionId),
                SelectedAnswerId: a.SelectedAnswerId.HasValue
                    ? ToeicPart7AnswerId.From(a.SelectedAnswerId.Value)
                    : (ToeicPart7AnswerId?)null,
                IsCorrect: isCorrect
            );
        }).ToList();

        var correctCount = answerResults.Count(a => a.IsCorrect);
        var userId = UserId.From(1);
        var session = new ToeicSession(userId, command.Answers.Count(), correctCount, ToeicPart.Part7);

        foreach (var answer in answerResults)
        {
            session.Part7Answers.Add(new Part7QuizSessionAnswer(
                session.Id, answer.QuestionId, answer.SelectedAnswerId, answer.IsCorrect));
        }

        foreach (var tagId in command.TagIds)
        {
            session.ToeicSessionTags.Add(new ToeicSessionTag(
                TagId.From(tagId)));
        }

        foreach (var answer in answerResults.Where(a => a.SelectedAnswerId.HasValue))
        {
            var spec = new UserToeicPart7QuestionScoreByUserAndQuestionSpec(userId, answer.QuestionId);
            var score = await _part7ScoreRepo.FirstOrDefaultAsync(spec, ct);
            if (score is null)
            {
                score = new UserToeicPart7QuestionScore(userId, answer.QuestionId);
                score.AddScore(answer.IsCorrect);
                await _part7ScoreRepo.AddAsync(score, ct);
            }
            else
            {
                score.AddScore(answer.IsCorrect);
                await _part7ScoreRepo.UpdateAsync(score, ct);
            }
        }

        await _sessionRepo.AddAsync(session, ct);
        return session.Id;
    }
}
