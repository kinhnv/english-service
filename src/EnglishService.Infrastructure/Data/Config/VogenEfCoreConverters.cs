using EnglishService.Core.MediaAggregate;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.ToeicAggregate;
using Vogen;

namespace EnglishService.Infrastructure.Data.Config;

[EfCoreConverter<KnowledgeTopicId>]
[EfCoreConverter<DictionaryWordId>]
[EfCoreConverter<TagId>]
[EfCoreConverter<MediaFileId>]
[EfCoreConverter<ToeicItemId>]
[EfCoreConverter<ToeicQuestionId>]
[EfCoreConverter<ToeicAnswerId>]
[EfCoreConverter<ToeicPassageId>]
internal partial class VogenEfCoreConverters;
