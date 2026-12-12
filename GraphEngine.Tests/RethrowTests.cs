// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class RethrowTests : TestBase
{
    [TestMethod]
    public void Default()
    {
        var expected =
            Expression.Rethrow();

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                a :Rethrow ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Type()
    {
        var expected =
            Expression.Rethrow(
                typeof(Exception));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                a :Rethrow ;
                :throwType [
                    :typeName "System.Exception";
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
