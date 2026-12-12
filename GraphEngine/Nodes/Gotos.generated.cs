// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public class GotoNode : BaseGotoNode
{
    protected GotoNode(INode node, IGraph graph) : base(node, graph, Goto) { }

    protected override GotoExpressionKind Kind => GotoExpressionKind.Goto;

    public static new GotoNode Wrap(INode node, IGraph graph) => node switch
    {
        GotoNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class ReturnNode : BaseGotoNode
{
    protected ReturnNode(INode node, IGraph graph) : base(node, graph, Return) { }

    protected override GotoExpressionKind Kind => GotoExpressionKind.Return;

    public static new ReturnNode Wrap(INode node, IGraph graph) => node switch
    {
        ReturnNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class BreakNode : BaseGotoNode
{
    protected BreakNode(INode node, IGraph graph) : base(node, graph, Break) { }

    protected override GotoExpressionKind Kind => GotoExpressionKind.Break;

    public static new BreakNode Wrap(INode node, IGraph graph) => node switch
    {
        BreakNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class ContinueNode : BaseGotoNode
{
    protected ContinueNode(INode node, IGraph graph) : base(node, graph, Continue) { }

    protected override GotoExpressionKind Kind => GotoExpressionKind.Continue;

    public static new ContinueNode Wrap(INode node, IGraph graph) => node switch
    {
        ContinueNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
