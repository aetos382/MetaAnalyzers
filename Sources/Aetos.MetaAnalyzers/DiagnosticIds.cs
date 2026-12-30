namespace Aetos.MetaAnalyzers;

/// <summary>
/// Diagnostic IDs reported by the analyzers of this package.
/// </summary>
/// <remarks>
/// Prefix: AMA. The leading digits of the number are the category number.
/// Never reuse a number that has shipped.
/// </remarks>
public static class DiagnosticIds
{
    public const string DiagnosticIdShouldFollowFormat = "AMA1001";
}
