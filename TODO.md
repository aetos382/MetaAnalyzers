# TODO

実装する検査と、実装を検討する検査の一覧。実装したものは、この文書から消す。

## 範囲

`Microsoft.CodeAnalysis.Analyzers` を補完する NuGet パッケージにする。

- 検査するのは、1 つのコンパイルから見えるものだけにする。複数のプロジェクトにまたがるものは、aetos382/agent-plugins の `roslyn-analyzer` プラグインの補助ツールなどに任せる。
- `Microsoft.CodeAnalysis.Analyzers` が既に報告するものは検査しない。
- 検査は、次の 2 種類に分ける。
  - 決まりの検査：`add-diagnostic` スキルが前提とする固定のレイアウトの決まりが守られているか。決まりは、aetos382/agent-plugins の [`add-diagnostic` スキルの参照文書](https://github.com/aetos382/agent-plugins/tree/main/plugins/roslyn-analyzer/skills/add-diagnostic/references)にある。こちらが主な目的である。
  - 一般的な検査：Roslyn アナライザーが一般に守るべきルールのうち、標準で検査されないもの。

2 種類の検査は、診断のカテゴリを分け、どちらも既定で有効にする。決まりに従わないリポジトリでは、`.globalconfig` の `dotnet_analyzer_diagnostic.category-<カテゴリ>.severity = none` で、決まりの検査をまとめて無効にする。

決まりの検査は、自動生成と判別されるコードも対象にする。決まりでは、対象のファイルを生成しないので、例外を設けない。一般的な検査は、自動生成のコードを対象にしない。報告されても、使う人が直せないことが多いためである。

診断の ID の接頭辞は `AMA` とする。

「標準では報告なし」と書いたものは、違反例を `Microsoft.CodeAnalysis.Analyzers` 5.13.0 でビルドして確かめた（2026-12-30）。書いていないものは、作る前に確かめる。

## 決まりの検査

### ID とカテゴリの定義

- 抑制の ID が、接頭辞、`S`、0001 からの 4 桁の番号でできている。`ABCS0000` は誤り。補助ツールは `0000` を誤りとしない。
- 接頭辞が 1 つに揃っている。ID の定数と、AnalyzerReleases の行を見る。標準では報告なし。補助ツールは、定数どうししか比べず、接頭辞の違う行は無視する。
- 定義ファイルの中で、ID の値が重複していない。標準の RS1019 が報告したのは、別のアナライザー クラスとの重複だけである。抑制の ID の重複は、標準では報告なし。
- `DiagnosticIds.cs` と `SuppressionIds.cs` に、`const string` でないフィールドが無い。補助ツールは見ない。記述子に渡した ID が定数でないことは、RS1017 が報告する。
- ID の値が文字列リテラルで、ほかの定数を連結したものでない。
- `DiagnosticIds.cs` の定数が、番号の順に並んでいる。
- カテゴリ名が英字だけでできている。`DiagnosticCategories.cs` の定数の値と、AnalyzerReleases の行を見る。補助ツールは、`next-id` に渡された名前しか見ない。
- `DiagnosticCategories.cs` の定数の名前と値が同じである。
- `category` 引数が、ID の番号が表すカテゴリと一致する。番号とカテゴリの対応は、AnalyzerReleases の `### New Rules` の行から読む。標準の RS1018 でも検査できるが、対応表のファイル（`DiagnosticCategoryAndIdRanges.txt`）を別に持つことになる。
- 出荷した診断のカテゴリを変えていない。`### Changed Rules` の行で、新しいカテゴリと古いカテゴリが違うものを報告する。カテゴリを変えたいときは、診断を削除して、新しい ID で足し直す。標準では報告なし。

### 記述子

- ID、カテゴリ、独自のカスタム タグを、定義ファイルの定数で参照している。
- 記述子のフィールド名、ID の定数名、リソース名（`{Name}Title` など）が揃っている。
- タイトル、メッセージ、説明、抑制の理由が、リテラルでなくリソースである。標準の RS1007 は、リテラルの診断の記述子を報告するが、既定で無効である。抑制の記述子は、RS1007 を有効にしても報告しない。
- 説明がある。
- ヘルプ リンクが `https://github.com/<所有者>/<リポジトリ>/blob/main/docs/rules/<ID>.md` の形で、`<ID>` が記述子の ID と一致する。標準の RS1015 は、有無だけを見る。既定で無効である。
- 記述子の置き場所と可視性が決まりどおりである。`DiagnosticDescriptors.cs` があればそこに `internal` で、無ければ報告するクラスに `private` で置く。
- 記述子のコンストラクターの引数に名前を付けている。
- 予約されたカスタム タグ（`Compiler`、`Telemetry`、`AnalyzerException`、`Build`、`EditAndContinue`）を使っていない。
- 報告した抑制が `SupportedSuppressions` に載っている。標準では報告なし。診断が `SupportedDiagnostics` に載っていないことは、RS1005 が報告する。

### リソース

`Microsoft.CodeAnalysis.ResxSourceGenerator` は、既定でサテライトも含むすべての resx を `AdditionalFiles` に入れるので、アナライザーから読める。サテライトかどうかは、メタデータの `WithCulture` で分かる。

- resx が、`Resources.resx` とそのカルチャ ファイルだけである。
- `NeutralLanguage` が `en-US` である。
- ニュートラルの文字列とコメントが、ASCII の文字だけでできている。
- ニュートラルの、プレースホルダーのある項目にコメントがあり、すべての番号に触れている。
- サテライトの項目に、コメントが無い。
- ニュートラルとサテライトで、プレースホルダーが揃っている。
- ニュートラルとサテライトで、項目の有無が揃っている。訳に自信が持てない項目は、サテライトから省いてよい決まりなので、サテライトでの欠落は警告でなく情報にする案がある。
- 項目が、ID の順に並んでいる。
- 日本語の文字列の句読点が、決まりどおりである。

#### 日本語の文字列の句読点

RS1031、RS1032、RS1033 の句読点の検査に相当するものを、日本語の文字列に対して行う。「.」の代わりに「。」を判定する。

| 文字列 | 決まり | 元の規則 |
| --- | --- | --- |
| タイトル | 1 つの文だけで、「。」で終わらない | RS1031 |
| メッセージ | 1 つの文なら「。」で終わらず、複数の文なら「。」で終わる | RS1032 |
| 説明 | 「。」などの句読点で終わる | RS1033 |

対象は、`Resources.ja.resx` と `Resources.ja-JP.resx` である。`NeutralLanguage` は `en-US` に決まっているので、ニュートラルが日本語の場合は扱わない。

RS1032 と RS1033 は、`Resources.ja.resx` に規則に反する文字列があっても何も報告しない（5.9.0 のビルドで確認）。

未決：

- 説明の末尾に、「。」のほかに何を認めるか（「！」「？」など）。
- 「」や（）の中の「。」を、文の区切りと見なすか。

## 一般的な検査

ここに挙げたものは、すべて標準では報告なし。

### 実行時に失敗するか、黙って動かないもの

| 検査 | 実例 |
| --- | --- |
| `Diagnostic.Create` に渡す引数の数と、メッセージの `{0}` の数が合わない | なし |
| `CodeFixProvider` に `[ExportCodeFixProvider]` が無い。`CodeRefactoringProvider` に `[ExportCodeRefactoringProvider]` が無い | EventSourceToolkit の `EventListenerCodeFixProvider`（作りかけ） |
| `IIncrementalGenerator` の実装に `[Generator]` が無い | なし |
| `SupportedDiagnostics` や `FixableDiagnosticIds` などで、初期化していない `ImmutableArray<T>` を返している | EventSourceToolkit の `EventListenerCodeFixProvider`（作りかけ） |
| 複数の ID を扱うサプレッサーが、診断の ID を確かめずに抑制を作っている | なし |
| 項目ごとに呼ばれる出力処理で、`AddSource` に渡すファイル名が定数である | なし |

### 状態の持ち方

| 検査 | 実例 |
| --- | --- |
| アナライザーのインスタンス フィールドを、解析の処理の中で書き換えている | なし |
| ジェネレーターが、フィールドや外側の変数に状態をためている | なし |

### 性能とキャンセル

| 検査 | 実例 |
| --- | --- |
| `CompilationProvider` をそのまま出力につないでいる。編集のたびに出力を作り直す | BlueBlaze の `CommandSourceGenerator` |
| インクリメンタル ジェネレーターの途中の値に、中身で比較できないもの（シンボル、構文ノード、`HashSet<T>`、`IReadOnlyList<T>` など）が入っている。キャッシュが効かなくなる | BlueBlaze の `CommandSourceGenerator` と `ParseResult` |
| ノードやシンボルごとの処理の中で、型の検索を毎回やり直している。`RegisterCompilationStartAction` で 1 回にできる | EventSourceToolkit の `EventSourceClassSignatureAnalyzer` と `EventSourceMethodSignatureAnalyzer` |
| `context.CancellationToken` があるのに、`GetRoot` や `GetDeclaredSymbol` などに渡していない。引数で受け取ったトークンの渡し忘れは CA2016 が報告するので、対象にしない | PSAsync2 の `AsyncMethodDiagnosticSuppressor` |
| 属性の付いた型を、`ForAttributeWithMetadataName` でなく `CreateSyntaxProvider` で探している | なし |

## 作る順番の案

1. 決まりの検査のうち、抑制の ID の形、接頭辞、重複、カテゴリと番号の対応、出荷した診断のカテゴリの変更、名前の揃い、ヘルプ リンク。ID は出荷すると直しにくく、名前とリンクの食い違いは目視で見落としやすいためである。
2. 一般的な検査のうち、引数の数、属性の付け忘れ、初期化していない `ImmutableArray<T>`。欠陥だとはっきり言えるためである。

処理の流れや型の中身を追う必要があるもの（サプレッサーの ID の確認、`AddSource` のファイル名、ジェネレーターの状態、途中の値の比較、`CreateSyntaxProvider` の使い方）は、誤検出しやすいので後にする。
