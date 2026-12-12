// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class TypeBinaryTests : TestBase
{
    [TestMethod]
    public void TypeEqual()
    {
        var expected =
            Expression.TypeEqual(
                Expression.Empty(),
                typeof(object));

        const string actual = """
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :typeBinaryExpressionType xt:TypeEqual ;
                :typeBinaryExpression [
                    a :Empty ;
                ];
                :typeBinaryType [
                    :typeName "System.Object" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void TypeIs()
    {
        var expected =
            Expression.TypeIs(
                Expression.Empty(),
                typeof(object));

        const string actual = """
            @prefix : <http://example.com/> .
            @prefix xt: <http://example.com/ExpressionTypes/> .

            :s
                :typeBinaryExpressionType xt:TypeIs ;
                :typeBinaryExpression [
                    a :Empty ;
                ];
                :typeBinaryType [
                    :typeName "System.Object" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
