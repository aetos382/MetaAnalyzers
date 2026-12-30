using System;
using System.Collections.Immutable;
using System.IO;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Aetos.MetaAnalyzers;

/// <summary>
/// Checks the diagnostic IDs that are defined in <c>DiagnosticIds.cs</c>.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DiagnosticIdAnalyzer : DiagnosticAnalyzer
{
    private const string DefinitionFileName = "DiagnosticIds.cs";

    // 接頭辞（大文字 2～6 字）、カテゴリの番号（1～99）、001 からの 3 桁の番号。
    private static readonly Regex IdFormat = new(
        @"\A[A-Z]{2,6}[1-9][0-9]?(?!000)[0-9]{3}\z",
        RegexOptions.CultureInvariant);

    private static readonly DiagnosticDescriptor DiagnosticIdShouldFollowFormat = new(
        id: DiagnosticIds.DiagnosticIdShouldFollowFormat,
        title: new LocalizableResourceString(nameof(Resources.DiagnosticIdShouldFollowFormatTitle), Resources.ResourceManager, typeof(Resources)),
        messageFormat: new LocalizableResourceString(nameof(Resources.DiagnosticIdShouldFollowFormatMessage), Resources.ResourceManager, typeof(Resources)),
        category: DiagnosticCategories.Convention,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: new LocalizableResourceString(nameof(Resources.DiagnosticIdShouldFollowFormatDescription), Resources.ResourceManager, typeof(Resources)),
        helpLinkUri: "https://github.com/aetos382/MetaAnalyzers/blob/main/docs/rules/AMA1001.md");

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        [DiagnosticIdShouldFollowFormat];

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        context.EnableConcurrentExecution();

        // 決まりでは DiagnosticIds.cs を生成しないので、自動生成と判別されるファイルも例外にせずに検査する。
        context.ConfigureGeneratedCodeAnalysis(
            GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);

        context.RegisterSyntaxNodeAction(AnalyzeField, SyntaxKind.FieldDeclaration);
    }

    private static void AnalyzeField(SyntaxNodeAnalysisContext context)
    {
        if (!string.Equals(Path.GetFileName(context.Node.SyntaxTree.FilePath), DefinitionFileName, StringComparison.Ordinal))
        {
            return;
        }

        foreach (var declarator in ((FieldDeclarationSyntax)context.Node).Declaration.Variables)
        {
            if (declarator.Initializer is not { Value: { } valueSyntax } ||
                context.SemanticModel.GetDeclaredSymbol(declarator, context.CancellationToken) is not IFieldSymbol
                {
                    Type.SpecialType: SpecialType.System_String,
                    HasConstantValue: true,
                } field)
            {
                continue;
            }

            var id = field.ConstantValue as string ?? string.Empty;
            if (!IdFormat.IsMatch(id))
            {
                context.ReportDiagnostic(Diagnostic.Create(DiagnosticIdShouldFollowFormat, valueSyntax.GetLocation(), id));
            }
        }
    }
}
