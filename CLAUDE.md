# MetaAnalyzers

Roslyn アナライザーの実装を検査するアナライザー。NuGet パッケージとして配り、`Microsoft.CodeAnalysis.Analyzers` と一緒に使う。

これから作る検査の一覧は [TODO.md](TODO.md) にある。

## 検査の種類

検査は 2 種類ある。

| 種類 | 調べること | カテゴリ |
| --- | --- | --- |
| 決まりの検査 | `add-diagnostic` スキルの決まりどおりに書かれているか | `Convention` |
| 一般的な検査 | どのアナライザーにも当てはまる間違いが無いか | `Correctness` |

主な目的は、決まりの検査である。決まりは、aetos382/agent-plugins の [`add-diagnostic` スキルの参照文書](https://github.com/aetos382/agent-plugins/tree/main/plugins/roslyn-analyzer/skills/add-diagnostic/references)に書いてある。

どちらも既定で有効にする。`add-diagnostic` の決まりを使わないリポジトリは、`.globalconfig` に `dotnet_analyzer_diagnostic.category-Convention.severity = none` と書けば、決まりの検査をまとめて止められる。

## 検査を作るときの決まり

- 診断の ID の接頭辞は `AMA` とする。
- `Microsoft.CodeAnalysis.Analyzers` が報告するものは、検査しない。
- 1 つのプロジェクトをコンパイルするだけで分かることを検査する。複数のプロジェクトを見比べないと分からないことは、`roslyn-analyzer` プラグインの補助ツールに任せる。
