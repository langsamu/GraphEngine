// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class TargetTests
{
    [TestMethod]
    public void SameGraph()
    {
        var (g, l) = CreateGraph("a");

        LabelNode.Wrap(l, g).Target.LinqTarget.Should().BeSameAs(LabelNode.Wrap(l, g).Target.LinqTarget);
    }

    [TestMethod]
    public void DifferentGraphs()
    {
        var (g1, l1) = CreateGraph("a");
        var (g2, l2) = CreateGraph("b");

        var target1 = LabelNode.Wrap(l1, g1).Target.LinqTarget;
        var target2 = LabelNode.Wrap(l2, g2).Target.LinqTarget;

        target1.Should().NotBeSameAs(target2);
        target1.Name.Should().Be("a");
        target2.Name.Should().Be("b");
    }

    private static (IGraph, INode) CreateGraph(string name)
    {
        var g = new Graph();
        var l = new BlankNode("l");
        var t = new BlankNode("t");
        g.Assert(l, Vocabulary.LabelTarget, t);
        g.Assert(t, Vocabulary.TargetName, g.CreateLiteralNode(name));

        return (g, l);
    }
}
