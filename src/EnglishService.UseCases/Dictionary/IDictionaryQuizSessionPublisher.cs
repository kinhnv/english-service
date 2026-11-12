using EnglishService.Core.DictionaryQuizSessionAggregate;

namespace EnglishService.UseCases.Dictionary;

/// <summary>Publishes a submitted session's score (MyAssistant's calendar Dictionary slots read it). Never throws.</summary>
public interface IDictionaryQuizSessionPublisher
{
  bool Publish(DictionaryQuizSession session);
}
