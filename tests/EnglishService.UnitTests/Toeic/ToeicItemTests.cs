namespace EnglishService.UnitTests.Toeic;

public class ToeicItemTests
{
    private static List<ToeicAnswerContent> A(int n, int correct = 0, string p = "a") =>
        Enumerable.Range(0, n).Select(i => new ToeicAnswerContent($"{p}{i}", i == correct)).ToList();
    private static ToeicQuestionContent Q(string? text, int answers = 4, int correct = 0) => new(text, null, A(answers, correct));
    private static readonly ToeicFile Png = new("image/png", [137, 80, 78, 71]);
    private static ToeicContent C(string? text = null, ToeicFile? image = null, List<ToeicQuestionContent>? qs = null, List<ToeicPassageContent>? ps = null, string? title = null) =>
        new(title, text, image, null, " why ", ps ?? [], qs ?? []);
    private static string Blanks => "a _____ b _____ c _____ d _____";

    public static TheoryData<int, ToeicContent> Valid => new()
    {
        { 1, C(image: Png, qs: [Q(null)]) },
        { 2, C(qs: [Q("Where?", 3)]) },
        { 3, C("talk", qs: [Q("q1"), Q("q2"), Q("q3")]) },
        { 4, C("talk", qs: [Q("q1"), Q("q2"), Q("q3")]) },
        { 5, C(qs: [Q("He ___.")]) },
        { 6, C(Blanks, title: "Memo", qs: [Q(null), Q(null), Q(null), Q(null)]) },
        { 7, C(ps: [new(PassagePart7Type.Email, "Mail", "Dear")], qs: [Q("q1"), Q("q2")]) },
        // pre-2016 format: part 6 with 3 blanks, part 7 single passage with 5 questions
        { 6, C("a _____ b _____ c _____", qs: [Q(null), Q(null), Q(null)]) },
        { 7, C(ps: [new(PassagePart7Type.Article, null, "x")], qs: [Q("1"), Q("2"), Q("3"), Q("4"), Q("5")]) },
    };

    [Theory, MemberData(nameof(Valid))]
    public void Every_part_accepts_its_shape(int part, ToeicContent content) =>
        ToeicItem.Create(ToeicPart.FromValue(part), content).IsSuccess.ShouldBeTrue();

    public static TheoryData<int, ToeicContent> Invalid => new()
    {
        { 1, C(qs: [Q(null)]) },                                           // no image
        { 2, C(qs: [Q("Where?", 4)]) },                                    // part 2 has 3 answers
        { 3, C("talk", qs: [Q("q1"), Q("q2")]) },                          // 3 questions
        { 5, C(qs: [Q("x", 4, correct: -1)]) },                            // no correct answer
        { 6, C("no blanks", qs: [Q(null), Q(null), Q(null), Q(null)]) },  // 3 or 4 blanks
        { 6, C("a _____ b _____ c _____", qs: [Q(null), Q(null), Q(null), Q(null)]) }, // one question per blank
        { 6, C(Blanks, qs: [Q(null), Q(null), Q(null)]) },                // one question per blank
        { 7, C(ps: [new(PassagePart7Type.Email, null, "x")], qs: [Q("1"), Q("2"), Q("3"), Q("4"), Q("5"), Q("6")]) }, // single → 2–5
        { 7, C(qs: [Q("1"), Q("2")]) },                                    // no passage
    };

    [Theory, MemberData(nameof(Invalid))]
    public void Every_part_rejects_a_wrong_shape(int part, ToeicContent content) =>
        ToeicItem.Create(ToeicPart.FromValue(part), content).Status.ShouldBe(ResultStatus.Invalid);

    [Fact]
    public void Normalize_drops_fields_the_part_does_not_use_and_trims()
    {
        var item = ToeicItem.Create(ToeicPart.Part5, C("ignored", Png, [new("He ___.", " e ", A(4))], title: "ignored")).Value;
        (item.Text, item.Image, item.Title, item.Audio, item.Explanation).ShouldBe((null, null, null, null, "why"));
    }

    [Fact]
    public void Update_edits_children_in_place()
    {
        var item = ToeicItem.Create(ToeicPart.Part3, C("talk", qs: [Q("q1"), Q("q2"), Q("q3")])).Value;
        var q0 = item.Questions[0];
        var a0 = q0.Answers[0];

        item.Update(C("talk 2", qs: [new("Q1!", null, A(4, 2, "x")), Q("q2"), Q("q3")])).IsSuccess.ShouldBeTrue();

        item.Questions[0].ShouldBeSameAs(q0);
        q0.Answers[0].ShouldBeSameAs(a0);
        (q0.Text, a0.Text, q0.Answers[2].IsCorrect).ShouldBe(("Q1!", "x0", true));
    }

    [Fact]
    public void Invalid_update_changes_nothing()
    {
        var item = ToeicItem.Create(ToeicPart.Part2, C(qs: [Q("Where?", 3)])).Value;
        item.Update(C(qs: [Q("", 3)])).Status.ShouldBe(ResultStatus.Invalid);
        item.Questions[0].Text.ShouldBe("Where?");
    }

    [Fact]
    public void Idempotency_key_follows_content()
    {
        var a = ToeicItem.Create(ToeicPart.Part5, C(qs: [Q("He ___.")])).Value;
        var b = ToeicItem.Create(ToeicPart.Part5, C(qs: [Q("  he ___. ")])).Value;
        var c = ToeicItem.Create(ToeicPart.Part5, C(qs: [Q("She ___.")])).Value;
        a.IdempotencyKey.ShouldBe(b.IdempotencyKey);
        a.IdempotencyKey.ShouldNotBe(c.IdempotencyKey);
    }

    [Fact]
    public void Audio_is_kept_for_parts_1_to_4_only_and_must_be_an_audio_type()
    {
        var mp3 = new ToeicFile("audio/mpeg", [1, 2, 3]);
        ToeicItem.Create(ToeicPart.Part2, C(qs: [Q("Where?", 3)]) with { Audio = mp3 }).Value.Audio.ShouldBe(new byte[] { 1, 2, 3 });
        ToeicItem.Create(ToeicPart.Part5, C(qs: [Q("He ___.")]) with { Audio = mp3 }).Value.Audio.ShouldBeNull();
        ToeicItem.Create(ToeicPart.Part2, C(qs: [Q("Where?", 3)]) with { Audio = new ToeicFile("image/png", [1]) }).Status.ShouldBe(ResultStatus.Invalid);
        ToeicItem.Create(ToeicPart.Part1, C(image: new ToeicFile("audio/mpeg", [1]), qs: [Q(null)])).Status.ShouldBe(ResultStatus.Invalid);
    }

    [Fact]
    public void Question_words_are_set_and_removed_in_place()
    {
        var item = ToeicItem.Create(ToeicPart.Part5, C(qs: [new("He ___.", null, A(4), [3, 5, 5])])).Value;
        item.Questions[0].Words.Select(w => w.DictionaryWordId.Value).ShouldBe([3, 5]);
        var kept = item.Questions[0].Words[1];

        item.Update(C(qs: [new("He ___.", null, A(4), [5, 8])])).IsSuccess.ShouldBeTrue();

        item.Questions[0].Words.Select(w => w.DictionaryWordId.Value).ShouldBe([5, 8]);
        item.Questions[0].Words[0].ShouldBeSameAs(kept);
    }
}
