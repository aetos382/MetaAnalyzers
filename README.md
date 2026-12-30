# MetaAnalyzers

Analyzers that check the implementation of Roslyn analyzers. They complement [Microsoft.CodeAnalysis.Analyzers](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/Microsoft.CodeAnalysis.Analyzers/Microsoft.CodeAnalysis.Analyzers.md) and do not report what it already reports.

> [!NOTE]
> This package is under development and has not been published.

## What it checks

There are two kinds of rules. Those implemented so far are listed in the [rule index](https://github.com/aetos382/MetaAnalyzers/blob/main/docs/rules/README.md).

- **Conventions**: whether a project follows the fixed layout that the `add-diagnostic` skill of the [roslyn-analyzer plugin](https://github.com/aetos382/agent-plugins/tree/main/plugins/roslyn-analyzer) relies on, such as the form of the diagnostic IDs and the names of the resources.
- **General rules**: mistakes that matter in any analyzer, code fix, or source generator and that Microsoft.CodeAnalysis.Analyzers does not report.

The IDs start with `AMA`, and every rule is enabled by default. The two kinds have separate categories, so a repository that does not follow the conventions can turn them off together in `.globalconfig`.

## Development

To build and test, run `dotnet build` and `dotnet test` in the root of the repository.

The pre-commit hook is defined in `.gitconfig` as a config-based hook (Git 2.54 or later). After cloning, enable it with `git config set --append --local include.path ../.gitconfig`.
