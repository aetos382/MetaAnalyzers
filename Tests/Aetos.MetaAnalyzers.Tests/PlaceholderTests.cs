using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aetos.MetaAnalyzers.Tests;

// テストが 1 件も無いと CI が失敗するので置いてある。本来のテストを書いたら、このファイルを消す。
[TestClass]
public sealed class PlaceholderTests
{
    [TestMethod]
    public void 本来のテストが無いとき_実行すると_成功する()
    {
    }
}
