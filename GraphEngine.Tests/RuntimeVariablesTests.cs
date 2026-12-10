// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class RuntimeVariablesTests : TestBase
{
    [TestMethod]
    public void Default()
    {
        var expected =
            LinqExpression.RuntimeVariables(
                LinqExpression.Parameter(
                    typeof(object)));

        const string actual = @"
@prefix : <http://example.com/> .

:s
    :runtimeVariablesVariables (
        [
            :parameterType [
                :typeName ""System.Object"" ;
            ] ;
        ]
    ) ;
.
";

        ShouldBe(actual, expected);
    }
}
