-- One-off cut-over (2026-11): copy TOEIC media from MyAssistant into EnglishService and point the URLs at the BFF.
-- Run once on the shared MSSQL as a user with access to both databases, AFTER english-service with the
-- AddMediaFiles migration is deployed and BEFORE my-assistant is stopped. Take a backup of EnglishService first.
-- Idempotent: rows already copied are skipped; URLs already rewritten no longer match the old prefix.
-- Ids are kept, so a URL only changes its prefix.
SET XACT_ABORT ON;
USE EnglishService;

DECLARE @old nvarchar(200) = N'https://api.i3rothers.io.vn/my-assistant/api/media/';
DECLARE @new nvarchar(200) = N'https://api.i3rothers.io.vn/one-portal-english/api/media/';

BEGIN TRAN;

;WITH urls AS (
    SELECT AudioUrl AS Url FROM dbo.ToeicQuestionPart1s
    UNION SELECT ImageUrl FROM dbo.ToeicQuestionPart1s
    UNION SELECT AudioUrl FROM dbo.ToeicQuestionPart2s
    UNION SELECT AudioUrl FROM dbo.ToeicConversationPart3s
    UNION SELECT AudioUrl FROM dbo.ToeicTalkPart4s
), ids AS (
    SELECT DISTINCT TRY_CAST(SUBSTRING(Url, LEN(@old) + 1, 20) AS int) AS Id
    FROM urls WHERE Url LIKE @old + N'%'
)
INSERT INTO dbo.MediaFiles (Id, FileName, ContentType, Data, CreatedAt)
SELECT m.Id, m.FileName, m.ContentType, m.Data, m.CreatedAt
FROM MyAssistant.dbo.MediaFiles m
JOIN ids ON ids.Id = m.Id
WHERE NOT EXISTS (SELECT 1 FROM dbo.MediaFiles e WHERE e.Id = m.Id);

PRINT CONCAT('media copied: ', @@ROWCOUNT);

UPDATE dbo.ToeicQuestionPart1s SET AudioUrl = REPLACE(AudioUrl, @old, @new) WHERE AudioUrl LIKE @old + N'%';
UPDATE dbo.ToeicQuestionPart1s SET ImageUrl = REPLACE(ImageUrl, @old, @new) WHERE ImageUrl LIKE @old + N'%';
UPDATE dbo.ToeicQuestionPart2s SET AudioUrl = REPLACE(AudioUrl, @old, @new) WHERE AudioUrl LIKE @old + N'%';
UPDATE dbo.ToeicConversationPart3s SET AudioUrl = REPLACE(AudioUrl, @old, @new) WHERE AudioUrl LIKE @old + N'%';
UPDATE dbo.ToeicTalkPart4s SET AudioUrl = REPLACE(AudioUrl, @old, @new) WHERE AudioUrl LIKE @old + N'%';

-- Every rewritten URL must point at a copied file; otherwise roll back.
IF EXISTS (
    SELECT 1 FROM (
        SELECT AudioUrl AS Url FROM dbo.ToeicQuestionPart1s UNION ALL SELECT ImageUrl FROM dbo.ToeicQuestionPart1s
        UNION ALL SELECT AudioUrl FROM dbo.ToeicQuestionPart2s UNION ALL SELECT AudioUrl FROM dbo.ToeicConversationPart3s
        UNION ALL SELECT AudioUrl FROM dbo.ToeicTalkPart4s) u
    WHERE u.Url LIKE @new + N'%'
      AND NOT EXISTS (SELECT 1 FROM dbo.MediaFiles e WHERE e.Id = TRY_CAST(SUBSTRING(u.Url, LEN(@new) + 1, 20) AS int)))
BEGIN
    ROLLBACK;
    THROW 50001, 'A TOEIC URL points to media missing in MyAssistant.MediaFiles; nothing changed.', 1;
END

COMMIT;
