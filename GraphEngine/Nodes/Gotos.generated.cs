// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public class GotoNode : BaseGotoNode
{
    protected GotoNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Goto) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Goto;

    public static GotoNode Wrap(INode node, IGraph graph) => node switch
    {
        GotoNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class ReturnNode : BaseGotoNode
{
    protected ReturnNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Return) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Return;

    public static ReturnNode Wrap(INode node, IGraph graph) => node switch
    {
        ReturnNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class BreakNode : BaseGotoNode
{
    protected BreakNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Break) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Break;

    public static BreakNode Wrap(INode node, IGraph graph) => node switch
    {
        BreakNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}

public class ContinueNode : BaseGotoNode
{
    protected ContinueNode(INode node, IGraph graph) : base(node, graph, Vocabulary.Continue) { }

    protected override Linq.GotoExpressionKind Kind => Linq.GotoExpressionKind.Continue;

    public static ContinueNode Wrap(INode node, IGraph graph) => node switch
    {
        ContinueNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
