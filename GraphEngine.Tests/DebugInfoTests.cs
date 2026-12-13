// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class DebugInfoTests : TestBase
{
    [TestMethod]
    public void Default()
    {
        var expected =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty),
                1,
                1,
                1,
                1);

        const string actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :debugInfoDocument [
                    :symbolDocumentFileName "" ;
                ] ;
                :debugInfoStartLine "1"^^xsd:int ;
                :debugInfoStartColumn "1"^^xsd:int ;
                :debugInfoEndLine "1"^^xsd:int ;
                :debugInfoEndColumn "1"^^xsd:int ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Language()
    {
        var expected =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty,
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a5")),
                1,
                1,
                1,
                1);

        const string actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :debugInfoDocument [
                    :symbolDocumentFileName "" ;
                    :symbolDocumentLanguage <urn:uuid:61eac4f1-bb04-4197-a7bd-eb5749f343a5> ;
                ] ;
                :debugInfoStartLine "1"^^xsd:int ;
                :debugInfoStartColumn "1"^^xsd:int ;
                :debugInfoEndLine "1"^^xsd:int ;
                :debugInfoEndColumn "1"^^xsd:int ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void LanguageVendor()
    {
        var expected =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty,
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a5"),
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a6")),
                1,
                1,
                1,
                1);

        const string actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :debugInfoDocument [
                    :symbolDocumentFileName "" ;
                    :symbolDocumentLanguage <urn:uuid:61eac4f1-bb04-4197-a7bd-eb5749f343a5> ;
                    :symbolDocumentLanguageVendor <urn:uuid:61eac4f1-bb04-4197-a7bd-eb5749f343a6> ;
                ] ;
                :debugInfoStartLine "1"^^xsd:int ;
                :debugInfoStartColumn "1"^^xsd:int ;
                :debugInfoEndLine "1"^^xsd:int ;
                :debugInfoEndColumn "1"^^xsd:int ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void LanguageVendorType()
    {
        var expected =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty,
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a5"),
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a6"),
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a7")),
                1,
                1,
                1,
                1);

        const string actual = """
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            @prefix : <http://example.com/> .

            :s
                :debugInfoDocument [
                    :symbolDocumentFileName "" ;
                    :symbolDocumentLanguage <urn:uuid:61eac4f1-bb04-4197-a7bd-eb5749f343a5> ;
                    :symbolDocumentLanguageVendor <urn:uuid:61eac4f1-bb04-4197-a7bd-eb5749f343a6> ;
                    :symbolDocumentDocumentType <urn:uuid:61eac4f1-bb04-4197-a7bd-eb5749f343a7> ;
                ] ;
                :debugInfoStartLine "1"^^xsd:int ;
                :debugInfoStartColumn "1"^^xsd:int ;
                :debugInfoEndLine "1"^^xsd:int ;
                :debugInfoEndColumn "1"^^xsd:int ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
