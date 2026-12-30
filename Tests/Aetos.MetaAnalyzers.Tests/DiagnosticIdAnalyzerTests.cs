using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aetos.MetaAnalyzers.Tests;

// 仕様は docs/rules/AMA1001.md にある。
[TestClass]
public sealed class DiagnosticIdAnalyzerTests(TestContext testContext)
{
    [TestMethod]
    [DataRow("AB1001")]
    [DataRow("ABCDEF1001")]
    [DataRow("ABC1999")]
    [DataRow("ABC9001")]
    [DataRow("ABC10001")]
    [DataRow("ABC99999")]
    public async Task 決まった形のIDがあるとき_解析すると_報告しない(string id)
    {
        var diagnostics = await this.AnalyzeAsync(
            $$"""public static class DiagnosticIds { public const string Name = "{{id}}"; }""").ConfigureAwait(false);

        Assert.IsEmpty(diagnostics);
    }

    [TestMethod]
    [DataRow("", DisplayName = "空の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("A1001", DisplayName = "接頭辞が 1 字の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABCDEFG1001", DisplayName = "接頭辞が 7 字の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("abc1001", DisplayName = "接頭辞が小文字の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC", DisplayName = "番号が無い ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC001", DisplayName = "カテゴリの番号が無い ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC0001", DisplayName = "カテゴリの番号が 0 の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC01001", DisplayName = "カテゴリの番号が 0 で始まる ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC100001", DisplayName = "カテゴリの番号が 3 桁の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC1000", DisplayName = "番号が 000 の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC10000", DisplayName = "カテゴリの番号が 2 桁で、番号が 000 の ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC-1001", DisplayName = "接頭辞と番号の間に別の文字がある ID があるとき、解析すると、値の位置に報告する")]
    [DataRow(" ABC1001", DisplayName = "前に別の文字がある ID があるとき、解析すると、値の位置に報告する")]
    [DataRow("ABC1001\\n", DisplayName = "後に改行がある ID があるとき、解析すると、値の位置に報告する")]
    public async Task 決まった形でないIDがあるとき_解析すると_値の位置に報告する(string id)
    {
        var diagnostics = await this.AnalyzeAsync(
            $$"""public static class DiagnosticIds { public const string Name = "{{id}}"; }""").ConfigureAwait(false);

        var diagnostic = Assert.ContainsSingle(diagnostics);
        Assert.AreEqual("AMA1001", diagnostic.Id);

        var text = await diagnostic.Location.SourceTree!.GetTextAsync(testContext.CancellationToken).ConfigureAwait(false);
        Assert.AreEqual($"\"{id}\"", text.ToString(diagnostic.Location.SourceSpan));
    }

    [TestMethod]
    public async Task 決まった形でないIDが複数あるとき_解析すると_すべての値の位置に報告する()
    {
        const string Source =
            """
            public static class DiagnosticIds
            {
                public const string First = "ABC1", Second = "ABC2";
                public const string Third = "ABC1001";
                public const string Fourth = "ABC4";
            }
            """;

        var diagnostics = await this.AnalyzeAsync(Source).ConfigureAwait(false);

        string[] expected = ["\"ABC1\"", "\"ABC2\"", "\"ABC4\""];

        // 報告の順序は決まっていないので、順序を問わずに比べる。
        CollectionAssert.AreEquivalent(
            expected,
            diagnostics.Select(d => Source[d.Location.SourceSpan.Start..d.Location.SourceSpan.End]).ToArray());
    }

    [TestMethod]
    public async Task 名前の違うファイルに決まった形でない定数があるとき_解析すると_報告しない()
    {
        var diagnostics = await this.AnalyzeAsync(
            """public static class Names { public const string Name = "ABC1"; }""",
            "Names.cs").ConfigureAwait(false);

        Assert.IsEmpty(diagnostics);
    }

    [TestMethod]
    public async Task 文字列の定数でないフィールドがあるとき_解析すると_報告しない()
    {
        var diagnostics = await this.AnalyzeAsync(
            """public static class DiagnosticIds { public const int Number = 1; public static readonly string Name = "ABC1"; }""").ConfigureAwait(false);

        Assert.IsEmpty(diagnostics);
    }

    private async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(string source, string fileName = "DiagnosticIds.cs")
    {
        var tree = CSharpSyntaxTree.ParseText(
            source,
            path: Path.Combine("Sources", fileName),
            cancellationToken: testContext.CancellationToken);

        var compilation = CSharpCompilation.Create(
            "Target",
            [tree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        Assert.IsEmpty(compilation.GetDiagnostics(testContext.CancellationToken));

        return await compilation
            .WithAnalyzers([new DiagnosticIdAnalyzer()])
            .GetAllDiagnosticsAsync(testContext.CancellationToken).ConfigureAwait(false);
    }
}
