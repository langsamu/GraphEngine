// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

public class TestBase
{
    protected static void ShouldBe(string rdf, Expression expected)
    {
        using var g = new Graph();
        g.LoadFromString(rdf);
        var s = g.GetUriNode(":s").In(g);

        var actual = ExpressionNode.Choose(s)!.LinqExpression;

        Console.WriteLine(actual.GetDebugView());

        actual.Should().Be(expected);
    }

    protected static void ShouldThrow<TException>(string rdf, string message)
        where TException : Exception
    {
        using var g = new Graph();
        g.LoadFromString(rdf);
        var s = g.GetUriNode(":s").In(g);

        var act = () => ExpressionNode.Choose(s)!.LinqExpression;

        act.Should().Throw<TException>().WithMessage(message);
    }
}
