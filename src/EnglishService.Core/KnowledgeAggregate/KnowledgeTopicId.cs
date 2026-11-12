using EnglishService.Core.Interfaces;
using Vogen;

namespace EnglishService.Core.KnowledgeAggregate;

[ValueObject<int>]
public readonly partial struct KnowledgeTopicId : IVogen<KnowledgeTopicId, int>
{
  private static Validation Validate(int value)
      => value > 0 ? Validation.Ok : Validation.Invalid("KnowledgeTopicId must be positive.");
}
