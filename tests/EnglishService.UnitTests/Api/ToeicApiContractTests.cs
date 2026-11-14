using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using EnglishService.Core.KnowledgeAggregate;
using EnglishService.Infrastructure.Data;

namespace EnglishService.UnitTests.Api;

/// <summary>
/// HTTP contract of the admin API, recorded as snapshots (ids and timestamps normalized). The refactor of the TOEIC
/// model must keep every response identical. Re-record on purpose with UPDATE_SNAPSHOTS=1.
/// </summary>
public class ToeicApiContractTests : IDisposable
{
    private readonly string _connection = SqlServer.Connection($"english_contract_{Guid.NewGuid():N}");
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _http;

    public ToeicApiContractTests()
    {
        if (!SqlServer.Available) { _factory = null!; _http = null!; return; }
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b
            .UseEnvironment("Testing")
            .UseSetting("ConnectionStrings:DefaultConnection", _connection)
            .UseSetting("Database:ApplyMigrationsOnStartup", "false")
            .UseSetting("Kafka:Enabled", "false")
            .UseSetting("MediaStorage:PublicBaseUrl", "https://api.test/one-portal-english"));
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate(); // the real migrations, like production
            db.KnowledgeTopics.Add(new KnowledgeTopic(KnowledgeTopicId.From(1), "Grammar"));
            db.SaveChanges();
        }
        _http = _factory.CreateClient();
        _http.DefaultRequestHeaders.Add("X-User-Id", "7");
        _http.DefaultRequestHeaders.Add("X-User-Firebase-Uid", "uid-7");
        _http.DefaultRequestHeaders.Add("X-User-Email", "a@x");
    }

    public void Dispose()
    {
        if (SqlServer.Available)
            using (var scope = _factory.Services.CreateScope())
                scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeleted();
        _http.Dispose();
        _factory.Dispose();
    }

    private static object[] Ans(int n, int correct, string p = "a") =>
        Enumerable.Range(0, n).Select(i => (object)new { text = $"{p}{i}", isCorrect = i == correct }).ToArray();

    private static object[] Qs(int n, bool withText = true, string p = "q", int word = 0) =>
        Enumerable.Range(0, n).Select(i => (object)(withText
            ? new { orderIndex = i, questionText = $"{p}{i}", explanation = $"{p}e{i}", answers = Ans(4, i % 4, $"{p}{i}a"), wordIds = i == 0 && word > 0 ? new[] { word } : [] }
            : new { orderIndex = i, explanation = $"{p}e{i}", answers = Ans(4, i % 4, $"{p}{i}a"), wordIds = i == 0 && word > 0 ? new[] { word } : [] })).ToArray();

    private const string Mp3 = "data:audio/mpeg;base64,SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjU4Ljc2LjEwMAAAAAAAAAAAAAAA";

    private static string Png(string variant) => $"data:image/png;base64,iVBORw0KGgo{variant}AAAA";

    private const string Blanks = "One _____ two _____ three _____ four _____ end.";

    public static TheoryData<string> Parts => new() { "part1", "part2", "part3", "part4", "part5", "part6", "part7" };

    private record Scenario(string Path, object Create, object Update, object Invalid, object Import);

    private static Scenario For(string part, int tag, int word) => part switch
    {
        "part1" => new("/api/toeic/toeic-question-part1s",
            new { image = Png("A"), audio = Mp3, explanation = "e", tagIds = new[] { tag }, knowledgeTopicIds = new[] { 1 }, wordIds = new[] { word }, answers = Ans(4, 1) },
            new { image = Png("B"), audio = (string?)null, explanation = "e2", tagIds = Array.Empty<int>(), knowledgeTopicIds = Array.Empty<int>(), answers = Ans(4, 3, "b") },
            new { image = Png("B"), answers = Ans(3, 0) },
            new { skipErrors = true, questions = new object[] {
                new { image = Png("C"), audio = Mp3, explanation = "ie", tags = new[] { "Office", "NewTag" }, answers = Ans(4, 2, "i") },
                new { image = "", answers = Ans(4, 0) } } }),
        "part2" => new("/api/toeic/toeic-question-part2s",
            new { questionText = "Where?", audio = Mp3, explanation = "e", tagIds = new[] { tag }, knowledgeTopicIds = new[] { 1 }, wordIds = new[] { word }, answers = Ans(3, 0) },
            new { questionText = "When?", audio = (string?)null, explanation = (string?)null, tagIds = Array.Empty<int>(), knowledgeTopicIds = Array.Empty<int>(), answers = Ans(3, 2, "b") },
            new { questionText = "When?", answers = Ans(4, 0) },
            new { skipErrors = true, questions = new object[] {
                new { questionText = "Imported?", explanation = "ie", tags = new[] { "Office" }, answers = Ans(3, 1, "i") },
                new { questionText = "", answers = Ans(3, 0) } } }),
        "part3" => new("/api/toeic/toeic-conversation-part3s",
            new { audio = Mp3, conversationText = "M: hi\nW: hello", explanation = "e", tagIds = new[] { tag }, knowledgeTopicIds = new[] { 1 }, questions = Qs(3, word: word) },
            new { audio = (string?)null, conversationText = "edited", explanation = (string?)null, tagIds = Array.Empty<int>(), knowledgeTopicIds = Array.Empty<int>(), questions = Qs(3, true, "u") },
            new { conversationText = "x", questions = Qs(2) },
            new { skipErrors = true, conversations = new object[] {
                new { conversationText = "imported", explanation = "ie", tags = new[] { "Office" }, questions = Qs(3, true, "i") },
                new { conversationText = "", questions = Qs(3) } } }),
        "part4" => new("/api/toeic/toeic-talk-part4s",
            new { audio = Mp3, talkText = "Welcome", explanation = "e", tagIds = new[] { tag }, knowledgeTopicIds = new[] { 1 }, questions = Qs(3, word: word) },
            new { audio = (string?)null, talkText = "edited", explanation = (string?)null, tagIds = Array.Empty<int>(), knowledgeTopicIds = Array.Empty<int>(), questions = Qs(3, true, "u") },
            new { talkText = "x", questions = Qs(2) },
            new { skipErrors = true, talks = new object[] {
                new { talkText = "imported", explanation = "ie", tags = new[] { "Office" }, questions = Qs(3, true, "i") },
                new { talkText = "", questions = Qs(3) } } }),
        "part5" => new("/api/toeic/toeic-question-part5s",
            new { text = "He ___ there.", explanation = "e", tagIds = new[] { tag }, knowledgeTopicIds = new[] { 1 }, wordIds = new[] { word }, answers = Ans(4, 1) },
            new { text = "She ___ here.", explanation = (string?)null, tagIds = Array.Empty<int>(), knowledgeTopicIds = Array.Empty<int>(), answers = Ans(4, 0, "b") },
            new { text = "x", answers = Ans(4, -1) },
            new { skipErrors = true, questions = new object[] {
                new { text = "Imported ___.", explanation = "ie", tags = new[] { "Office" }, answers = Ans(4, 3, "i") },
                new { text = "", answers = Ans(4, 0) } } }),
        "part6" => new("/api/toeic/toeic-passage-part6s",
            new { passageTitle = "Memo", passageText = Blanks, explanation = "e", tagIds = new[] { tag }, knowledgeTopicIds = new[] { 1 }, questions = Qs(4, false, word: word) },
            new { passageTitle = (string?)null, passageText = Blanks + " edited", explanation = (string?)null, tagIds = Array.Empty<int>(), knowledgeTopicIds = Array.Empty<int>(), questions = Qs(4, false, "u") },
            new { passageText = "no blanks", questions = Qs(4, false) },
            new { skipErrors = true, passages = new object[] {
                new { passageTitle = "Imp", passageText = Blanks + " imported", explanation = "ie", tags = new[] { "Office" }, questions = Qs(4, false, "i") },
                new { passageText = "", questions = Qs(4, false) } } }),
        "part7" => new("/api/toeic/toeic-passage-set-part7s",
            new { passageCount = 2, explanation = "e", tagIds = new[] { tag }, knowledgeTopicIds = new[] { 1 },
                passages = new object[] { new { orderIndex = 0, passageType = "Email", passageTitle = "Mail", passageText = "Dear" }, new { orderIndex = 1, passageType = "Notice", passageTitle = (string?)null, passageText = "Notice" } },
                questions = Qs(5, word: word) },
            new { passageCount = 1, explanation = (string?)null, tagIds = Array.Empty<int>(), knowledgeTopicIds = Array.Empty<int>(),
                passages = new object[] { new { orderIndex = 0, passageType = "Article", passageTitle = "News", passageText = "edited" } },
                questions = Qs(3, true, "u") },
            new { passageCount = 1, passages = new object[] { new { orderIndex = 0, passageType = "Article", passageText = "x" } }, questions = Qs(5) },
            new { skipErrors = true, sets = new object[] {
                new { explanation = "ie", tags = new[] { "Office" }, passages = new object[] { new { orderIndex = 0, passageType = "Chat", passageTitle = "Chat", passageText = "imported" } }, questions = Qs(2, true, "i") },
                new { passages = Array.Empty<object>(), questions = Qs(2) } } }),
        _ => throw new ArgumentOutOfRangeException(nameof(part)),
    };

    /// <summary>The create payload with every word id replaced (to hit the "word not found" rule).</summary>
    private static JsonNode Replace(object payload, string wordId)
    {
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        return JsonNode.Parse(Regex.Replace(json, @"""wordIds"":\[\d+\]", $@"""wordIds"":[{wordId}]"))!;
    }

    private async Task<JsonNode?> Record(List<JsonNode?> log, string step, HttpResponseMessage r, bool body = true)
    {
        var text = await r.Content.ReadAsStringAsync();
        JsonNode? json = null;
        if (body && text.Length > 0)
            try { json = JsonNode.Parse(text); } catch (JsonException) { json = text; }
        log.Add(new JsonObject { ["step"] = step, ["status"] = (int)r.StatusCode, ["body"] = json?.DeepClone() });
        return json;
    }

    [SqlServerTheory]
    [MemberData(nameof(Parts))]
    public async Task Part_crud_import_and_tag_counts(string part)
    {
        var log = new List<JsonNode?>();
        var tag = (await (await _http.PostAsJsonAsync("/api/english/tags", new { name = "Office" })).Content.ReadFromJsonAsync<JsonObject>())!["id"]!.GetValue<int>();
        var word = (await (await _http.PostAsJsonAsync("/api/dictionary/words", new { word = "office", wordType = "Noun", vietnameseMeaning = "văn phòng", tagIds = Array.Empty<int>() })).Content.ReadFromJsonAsync<JsonObject>())!["id"]!.GetValue<int>();
        var s = For(part, tag, word);

        var created = await Record(log, "create", await _http.PostAsJsonAsync(s.Path, s.Create));
        var id = created?["id"]?.GetValue<int>() ?? throw new Exception($"create failed: {created}");
        await Record(log, "list", await _http.GetAsync($"{s.Path}?page=1&take=20"));
        await Record(log, "list-search-miss", await _http.GetAsync($"{s.Path}?search=zzz&page=1&take=20"));
        await Record(log, "list-by-tag", await _http.GetAsync($"{s.Path}?tags={tag}&page=1&take=20"));
        await Record(log, "get", await _http.GetAsync($"{s.Path}/{id}"));
        await Record(log, "image-file", await _http.GetAsync($"{s.Path}/{id}/image"), body: false);
        await Record(log, "audio-file", await _http.GetAsync($"{s.Path}/{id}/audio"), body: false);
        await Record(log, "tags-after-create", await _http.GetAsync("/api/english/tags"));
        await Record(log, "word-links", await _http.GetAsync($"/api/dictionary/words/{word}"));
        await Record(log, "create-unknown-word", await _http.PostAsJsonAsync(s.Path, Replace(s.Create, "999999")), body: false);
        await Record(log, "update", await _http.PutAsJsonAsync($"{s.Path}/{id}", s.Update));
        await Record(log, "get-after-update", await _http.GetAsync($"{s.Path}/{id}"));
        await Record(log, "audio-file-after-update", await _http.GetAsync($"{s.Path}/{id}/audio"), body: false); // kept: not resent
        await Record(log, "update-invalid", await _http.PutAsJsonAsync($"{s.Path}/{id}", s.Invalid), body: false);
        await Record(log, "update-missing", await _http.PutAsJsonAsync($"{s.Path}/999999", s.Update), body: false);
        await Record(log, "import", await _http.PostAsJsonAsync($"{s.Path}/import", s.Import));
        await Record(log, "list-after-import", await _http.GetAsync($"{s.Path}?page=1&take=20"));
        await Record(log, "tags-after-import", await _http.GetAsync("/api/english/tags"));
        await Record(log, "import-again-dedupe", await _http.PostAsJsonAsync($"{s.Path}/import", s.Import));
        await Record(log, "delete", await _http.DeleteAsync($"{s.Path}/{id}"), body: false);
        await Record(log, "get-after-delete", await _http.GetAsync($"{s.Path}/{id}"), body: false);
        await Record(log, "delete-tag-in-use", await _http.DeleteAsync($"/api/english/tags/{tag}"), body: false);
        await Record(log, "delete-tag-force", await _http.DeleteAsync($"/api/english/tags/{tag}?force=true"), body: false);
        await Record(log, "list-after-tag-delete", await _http.GetAsync($"{s.Path}?page=1&take=20"));

        Snapshot.Match($"toeic-{part}", Normalize(new JsonArray(log.ToArray())));
    }

    [SqlServerFact]
    public async Task Dictionary_and_tags()
    {
        var log = new List<JsonNode?>();
        var tag = (await (await _http.PostAsJsonAsync("/api/english/tags", new { name = "Food" })).Content.ReadFromJsonAsync<JsonObject>())!["id"]!.GetValue<int>();
        var root = await Record(log, "create-root", await _http.PostAsJsonAsync("/api/dictionary/words", new { word = "eat", wordType = "Verb", vietnameseMeaning = "ăn", tagIds = new[] { tag } }));
        var rootId = root!["id"]!.GetValue<int>();
        var child = await Record(log, "create-derived", await _http.PostAsJsonAsync("/api/dictionary/words", new { word = "eater", wordType = "Noun", pronunciation = "/ˈiːtər/", vietnameseMeaning = "người ăn", rootWordId = rootId, tagIds = Array.Empty<int>() }));
        await Record(log, "create-duplicate", await _http.PostAsJsonAsync("/api/dictionary/words", new { word = "eat", wordType = "Verb", vietnameseMeaning = "x", tagIds = Array.Empty<int>() }), body: false);
        await Record(log, "list", await _http.GetAsync("/api/dictionary/words?page=1&take=20"));
        await Record(log, "list-filter", await _http.GetAsync($"/api/dictionary/words?tag={tag}&wordType=Verb&search=ea&page=1&take=20"));
        await Record(log, "get-root", await _http.GetAsync($"/api/dictionary/words/{rootId}"));
        await Record(log, "update", await _http.PutAsJsonAsync($"/api/dictionary/words/{child!["id"]}", new { word = "eaters", wordType = "Noun", vietnameseMeaning = "những người ăn", rootWordId = rootId, tagIds = new[] { tag } }), body: false);
        await Record(log, "get-derived", await _http.GetAsync($"/api/dictionary/words/{child["id"]}"));
        await Record(log, "import", await _http.PostAsJsonAsync("/api/dictionary/words/import", new { skipErrors = true, words = new object[] {
            new { word = "drink", wordType = "Verb", vietnameseMeaning = "uống", tags = new[] { "Food" } },
            new { word = "eat", wordType = "Verb", vietnameseMeaning = "dup" } } }));
        await Record(log, "tags", await _http.GetAsync("/api/english/tags"));
        await Record(log, "delete", await _http.DeleteAsync($"/api/dictionary/words/{child["id"]}"), body: false);
        await Record(log, "list-after-delete", await _http.GetAsync("/api/dictionary/words?page=1&take=20"));

        Snapshot.Match("dictionary", Normalize(new JsonArray(log.ToArray())));
    }

    // ── normalization: ids by (json path, value) → #n, timestamps → <time> ──

    private static readonly Regex IdName = new("(^id$|Id$|Ids$)", RegexOptions.IgnoreCase);
    private static readonly Regex Time = new(@"^\d{4}-\d{2}-\d{2}T");

    private static JsonNode Normalize(JsonNode root)
    {
        var ids = new Dictionary<string, string>();
        void Walk(JsonNode? node, string path, string? name)
        {
            switch (node)
            {
                case JsonObject o:
                    foreach (var (k, v) in o.ToList())
                    {
                        if (v is JsonValue jv && jv.TryGetValue<string>(out var s) && Time.IsMatch(s)) o[k] = "<time>";
                        else Walk(v, $"{path}.{k}", k);
                    }
                    break;
                case JsonArray a:
                    for (var i = 0; i < a.Count; i++)
                    {
                        if (name is not null && IdName.IsMatch(name) && a[i] is JsonValue av && av.TryGetValue<int>(out var n))
                            a[i] = Map($"{path}[]", n);
                        else Walk(a[i], $"{path}[]", name);
                    }
                    break;
                case JsonValue v when name is not null && IdName.IsMatch(name) && v.TryGetValue<int>(out var id):
                    v.ReplaceWith(Map(path, id));
                    break;
            }
        }
        string Map(string path, int value)
        {
            var key = $"{Regex.Replace(path, @"^\$\[\]\.body", "")}={value}";
            if (!ids.TryGetValue(key, out var p)) ids[key] = p = $"#{ids.Count(x => x.Key.StartsWith(key[..key.LastIndexOf('=')] + "=")) + 1}";
            return p;
        }
        var copy = root.DeepClone();
        Walk(copy, "$", null);
        return copy;
    }
}

/// <summary>Contract tests need a SQL Server (the model uses SQL Server types and the migrations are SQL Server's):
/// MSSQL_TEST_CONNECTION="Server=localhost,14333;User Id=sa;Password=...;TrustServerCertificate=true".</summary>
internal static class SqlServer
{
    private static readonly string? Base = Environment.GetEnvironmentVariable("MSSQL_TEST_CONNECTION");
    public static bool Available => !string.IsNullOrEmpty(Base);
    public static string Connection(string database) => $"{Base};Database={database}";
}

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute() { if (!SqlServer.Available) Skip = "MSSQL_TEST_CONNECTION not set"; }
}

public sealed class SqlServerTheoryAttribute : TheoryAttribute
{
    public SqlServerTheoryAttribute() { if (!SqlServer.Available) Skip = "MSSQL_TEST_CONNECTION not set"; }
}

internal static class Snapshot
{
    private static string Dir([System.Runtime.CompilerServices.CallerFilePath] string file = "") =>
        Path.Combine(Path.GetDirectoryName(file)!, "__snapshots__");

    public static void Match(string name, JsonNode actual)
    {
        var dir = Dir();
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{name}.json");
        var text = actual.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
        if (!File.Exists(path) || Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1")
        {
            File.WriteAllText(path, text + "\n");
            return;
        }
        var expected = File.ReadAllText(path).TrimEnd();
        if (expected != text)
        {
            File.WriteAllText(path + ".actual", text + "\n");
            Assert.Fail($"API contract changed for '{name}': compare {path} with {path}.actual");
        }
    }
}
