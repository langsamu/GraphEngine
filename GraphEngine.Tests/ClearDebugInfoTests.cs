// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class ClearDebugInfoTests : TestBase
{
    [TestMethod]
    public void Default()
    {
        var expected =
            Expression.ClearDebugInfo(
                Expression.SymbolDocument(
                    string.Empty));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                a :ClearDebugInfo ;
                :debugInfoDocument [
                    :symbolDocumentFileName "" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
