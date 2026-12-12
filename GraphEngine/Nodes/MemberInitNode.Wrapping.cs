// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class MemberInitNode : ExpressionNode
{
    protected MemberInitNode(INode node, IGraph graph) : base(node, graph) { }

    public NewNode NewExpression
    {
        get => this.Singular(MemberInitNewExpression, NewNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberInitNewExpression, value);
    }

    public IList<BaseBindNode> Bindings => this.List(MemberInitBindings, NodeMappings.From, BaseBindNode.Choose)!;

    public static new MemberInitNode Wrap(INode node, IGraph graph) => node switch
    {
        MemberInitNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
