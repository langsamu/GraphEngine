// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class ParameterTests
{
    [TestMethod]
    public void SameGraph()
    {
        var (g, p) = CreateGraph("System.String");

        ParameterNode.Wrap(p, g).LinqParameter.Should().BeSameAs(ParameterNode.Wrap(p, g).LinqParameter);
    }

    [TestMethod]
    public void DifferentGraphs()
    {
        var (g1, p1) = CreateGraph("System.String");
        var (g2, p2) = CreateGraph("System.Int32");

        var param1 = ParameterNode.Wrap(p1, g1).LinqParameter;
        var param2 = ParameterNode.Wrap(p2, g2).LinqParameter;

        param1.Should().NotBeSameAs(param2);
        param1.Type.Should().Be<string>();
        param2.Type.Should().Be<int>();
    }

    [TestMethod]
    public void Concurrent()
    {
        var (g, p) = CreateGraph("System.String");

        var results = new Linq.ParameterExpression[1000];
        Parallel.For(0, results.Length, i => results[i] = ParameterNode.Wrap(p, g).LinqParameter);

        results.Distinct().Should().ContainSingle();
    }

    private static (IGraph, INode) CreateGraph(string typeName)
    {
        var g = new Graph();
        var p = new BlankNode("p");
        var t = new BlankNode("t");
        g.Assert(p, Vocabulary.ParameterType, t);
        g.Assert(t, Vocabulary.TypeName, g.CreateLiteralNode(typeName));

        return (g, p);
    }
}
