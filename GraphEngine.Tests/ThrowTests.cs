// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class ThrowTests : TestBase
{
    [TestMethod]
    public void Default()
    {
        var expected =
            Expression.Throw(null);

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                a :Throw ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Value()
    {
        var expected =
            Expression.Throw(
                Expression.New(
                    typeof(ArgumentException)));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :throwValue [
                    :newType [
                        :typeName "System.ArgumentException";
                    ] ;
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Value_type()
    {
        var expected =
            Expression.Throw(
                Expression.New(
                    typeof(ArgumentException)),
                typeof(Exception));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :throwValue [
                    :newType [
                        :typeName "System.ArgumentException";
                    ] ;
                ] ;
                :throwType [
                    :typeName "System.Exception";
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }

    [TestMethod]
    public void Type()
    {
        var expected =
            Expression.Throw(
                null,
                typeof(Exception));

        const string actual = """
            @prefix : <http://example.com/> .

            :s
                :throwType [
                    :typeName "System.Exception";
                ] ;
            .
            """;

        ShouldBe(actual, expected);
    }
}
