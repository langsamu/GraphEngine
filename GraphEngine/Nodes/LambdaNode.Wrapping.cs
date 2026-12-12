// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class LambdaNode : ExpressionNode
{
    protected LambdaNode(INode node, IGraph graph) : base(node, graph) { }

    public ExpressionNode Body
    {
        get => this.Singular(LambdaBody, ExpressionNode.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LambdaBody, value);
    }

    public IList<ParameterNode> Parameters => this.List(LambdaParameters, NodeMappings.From, ParameterNode.Wrap)!;

    internal static LambdaNode Wrap(INode node, IGraph graph) => node switch
    {
        LambdaNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static LambdaNode? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
