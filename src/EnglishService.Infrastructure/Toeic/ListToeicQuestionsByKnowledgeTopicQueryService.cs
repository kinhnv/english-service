using EnglishService.Core.KnowledgeAggregate;
using EnglishService.UseCases.Toeic.Knowledge;

namespace EnglishService.Infrastructure.Toeic;

public class ListToeicQuestionsByKnowledgeTopicQueryService(AppDbContext _context) : IListToeicQuestionsByKnowledgeTopicQueryService
{
  public async Task<IReadOnlyList<LinkedToeicQuestionDto>> ListAsync(int knowledgeTopicId, CancellationToken ct)
  {
    if (knowledgeTopicId <= 0) return [];
    var topicId = KnowledgeTopicId.From(knowledgeTopicId);

    var part1 = await (from k in _context.ToeicPart1Knowledges.AsNoTracking()
                       join e in _context.ToeicQuestionPart1s.AsNoTracking() on k.ToeicQuestionPart1Id equals e.Id
                       where k.KnowledgeTopicId == topicId
                       select new LinkedToeicQuestionDto("part1", e.Id.Value, e.ImageUrl))
                      .ToListAsync(ct);
    var part2 = await (from k in _context.ToeicPart2Knowledges.AsNoTracking()
                       join e in _context.ToeicQuestionPart2s.AsNoTracking() on k.ToeicQuestionPart2Id equals e.Id
                       where k.KnowledgeTopicId == topicId
                       select new LinkedToeicQuestionDto("part2", e.Id.Value, e.QuestionText))
                      .ToListAsync(ct);
    var part3 = await (from k in _context.ToeicPart3Knowledges.AsNoTracking()
                       join e in _context.ToeicConversationPart3s.AsNoTracking() on k.ToeicConversationPart3Id equals e.Id
                       where k.KnowledgeTopicId == topicId
                       select new LinkedToeicQuestionDto("part3", e.Id.Value, e.ConversationText))
                      .ToListAsync(ct);
    var part4 = await (from k in _context.ToeicPart4Knowledges.AsNoTracking()
                       join e in _context.ToeicTalkPart4s.AsNoTracking() on k.ToeicTalkPart4Id equals e.Id
                       where k.KnowledgeTopicId == topicId
                       select new LinkedToeicQuestionDto("part4", e.Id.Value, e.TalkText))
                      .ToListAsync(ct);
    var part5 = await (from k in _context.ToeicQuestionPart5Knowledges.AsNoTracking()
                       join e in _context.ToeicQuestionPart5s.AsNoTracking() on k.ToeicQuestionPart5Id equals e.Id
                       where k.KnowledgeTopicId == topicId
                       select new LinkedToeicQuestionDto("part5", e.Id.Value, e.Text))
                      .ToListAsync(ct);
    var part6 = await (from k in _context.ToeicPart6Knowledges.AsNoTracking()
                       join e in _context.ToeicPassagePart6s.AsNoTracking() on k.ToeicPassagePart6Id equals e.Id
                       where k.KnowledgeTopicId == topicId
                       select new LinkedToeicQuestionDto("part6", e.Id.Value, e.PassageText))
                      .ToListAsync(ct);
    var part7 = await (from k in _context.ToeicPart7Knowledges.AsNoTracking()
                       join e in _context.ToeicPassageSetPart7s.AsNoTracking() on k.ToeicPassageSetPart7Id equals e.Id
                       where k.KnowledgeTopicId == topicId
                       let firstText = e.Passages.OrderBy(p => p.OrderIndex).Select(p => p.PassageText).FirstOrDefault()
                       select new LinkedToeicQuestionDto("part7", e.Id.Value, firstText ?? ""))
                      .ToListAsync(ct);

    return part1.Concat(part2).Concat(part3).Concat(part4).Concat(part5).Concat(part6).Concat(part7)
      .Select(dto => dto with { DisplayText = dto.DisplayText.Length > 100 ? dto.DisplayText[..100] : dto.DisplayText })
      .OrderBy(x => x.Part)
      .ThenBy(x => x.Id)
      .ToList();
  }
}
