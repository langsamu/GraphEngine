// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class RuntimeVariablesTests : TestBase
{
    [TestMethod]
    public void Default()
    {
        var expected =
            Expression.RuntimeVariables(
                Expression.Parameter(
                    typeof(object)));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :runtimeVariablesVariables (
                    [
                        :parameterType [
                            :typeName "System.Object" ;
                        ] ;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
