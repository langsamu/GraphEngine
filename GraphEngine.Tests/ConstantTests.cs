// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class ConstantTests : TestBase
{
    [TestMethod]
    public void Null()
    {
        var expected =
            Expression.Constant(
                null);

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                a :Constant ; # needs explicit type statement because there's no other predicate to infer from
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Null_with_type()
    {
        var expected =
            Expression.Constant(
                null,
                typeof(string));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :constantType [
                    :typeName "System.String" ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Uri()
    {
        var expected =
            Expression.Constant(
                UriFactory.Create("urn:s"));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :constantValue <urn:s> ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void LangString()
    {
        var expected =
            Expression.Constant(
                new GraphWrapperNode(new NodeFactory(new NodeFactoryOptions()).CreateLiteralNode(string.Empty, "en"), new VDS.RDF.Graph()));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :constantValue ""@en ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Long_value()
    {
        var expected =
            Expression.Constant(
                0L);

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :constantValue 0 ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Int_value()
    {
        var expected =
            Expression.Constant(
                0);

        const string actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :constantValue "0"^^xsd:int ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void String_value()
    {
        var expected =
            Expression.Constant(
                "x");

        const string actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :constantValue "x" ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
