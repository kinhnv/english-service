using EnglishService.Core.MediaAggregate;
using EnglishService.Core.DictionaryQuizSessionAggregate;
using EnglishService.Core.DictionaryWordAggregate;
using EnglishService.Core.EnglishAggregate;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Core.ToeicAggregate;
using EnglishService.Core.UserAggregate;
using Vogen;

namespace EnglishService.Infrastructure.Data.Config;

[EfCoreConverter<UserId>]
[EfCoreConverter<MediaFileId>]
[EfCoreConverter<KnowledgeTopicId>]
[EfCoreConverter<DictionaryWordId>]
[EfCoreConverter<DictionaryQuizSessionId>]
[EfCoreConverter<TagId>]
[EfCoreConverter<ToeicQuestionPart5Id>]
[EfCoreConverter<ToeicAnswerId>]
[EfCoreConverter<ToeicQuestionPart1Id>]
[EfCoreConverter<ToeicQuestionPart2Id>]
[EfCoreConverter<ToeicPart1AnswerId>]
[EfCoreConverter<ToeicPart2AnswerId>]
[EfCoreConverter<ToeicPassagePart6Id>]
[EfCoreConverter<ToeicQuestionPart6Id>]
[EfCoreConverter<ToeicPart6AnswerId>]
[EfCoreConverter<ToeicSessionId>]
[EfCoreConverter<ToeicPassageSetPart7Id>]
[EfCoreConverter<ToeicPassagePart7Id>]
[EfCoreConverter<ToeicQuestionPart7Id>]
[EfCoreConverter<ToeicPart7AnswerId>]
[EfCoreConverter<ToeicConversationPart3Id>]
[EfCoreConverter<ToeicQuestionPart3Id>]
[EfCoreConverter<ToeicPart3AnswerId>]
[EfCoreConverter<ToeicTalkPart4Id>]
[EfCoreConverter<ToeicQuestionPart4Id>]
[EfCoreConverter<ToeicPart4AnswerId>]
internal partial class VogenEfCoreConverters;
