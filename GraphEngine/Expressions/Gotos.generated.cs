// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Goto : BaseGoto
{
    protected Goto(INode node, IGraph graph) : base(node, graph, Vocabulary.Goto) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Goto;

    public static Goto Wrap(INode node, IGraph graph) => node switch
    {
        Goto { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class Return : BaseGoto
{
    protected Return(INode node, IGraph graph) : base(node, graph, Vocabulary.Return) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Return;

    public static Return Wrap(INode node, IGraph graph) => node switch
    {
        Return { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class Break : BaseGoto
{
    protected Break(INode node, IGraph graph) : base(node, graph, Vocabulary.Break) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Break;

    public static Break Wrap(INode node, IGraph graph) => node switch
    {
        Break { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class Continue : BaseGoto
{
    protected Continue(INode node, IGraph graph) : base(node, graph, Vocabulary.Continue) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Continue;

    public static Continue Wrap(INode node, IGraph graph) => node switch
    {
        Continue { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
