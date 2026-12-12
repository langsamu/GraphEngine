// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class BlockTests : TestBase
{
    [TestMethod]
    public void Expressions()
    {
        var expected =
            Expression.Block(
                Expression.Default(typeof(string)));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :blockExpressions (
                    [
                        :defaultType [
                            :typeName "System.String" ;
                        ] ;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void ExpressionsVariables()
    {
        var expected =
            Expression.Block(
                [
                    Expression.Parameter(
                        typeof(string)),
                ],
                [
                    Expression.Default(
                        typeof(string)),
                ]);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :blockVariables (
                    [
                        :parameterType [
                            :typeName "System.String" ;
                        ] ;
                    ]
                ) ;
                :blockExpressions (
                    [
                        :defaultType [
                            :typeName "System.String" ;
                        ] ;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void TypeExpressions()
    {
        var expected =
            Expression.Block(
                typeof(object),
                Expression.Default(typeof(string)));

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :blockType [
                    :typeName "System.Object" ;
                ] ;
                :blockExpressions (
                    [
                        :defaultType [
                            :typeName "System.String" ;
                        ] ;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void TypeExpressionsVariables()
    {
        var expected =
            Expression.Block(
                typeof(object),
                [
                    Expression.Parameter(
                        typeof(string)),
                ],
                [
                    Expression.Default(
                        typeof(string)),
                ]);

        var actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :blockType [
                    :typeName "System.Object" ;
                ] ;
                :blockVariables (
                    [
                        :parameterType [
                            :typeName "System.String" ;
                        ] ;
                    ]
                ) ;
                :blockExpressions (
                    [
                        :defaultType [
                            :typeName "System.String" ;
                        ] ;
                    ]
                ) ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
