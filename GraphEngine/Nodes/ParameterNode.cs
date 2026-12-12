// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ParameterNode
{
    /// <summary>
    /// Holds the <see cref="Linq.ParameterExpression"/> created for each parameter node, per graph, so that the same node in the same graph always gives the same parameter and different graphs never share one.
    /// The graph is a weak key, so the entries of a graph are released together with it.
    /// </summary>
    private static readonly ConditionalWeakTable<IGraph, ConcurrentDictionary<INode, Linq.ParameterExpression>> Cache = [];

    public override Linq.Expression LinqExpression => LinqParameter;

    public Linq.ParameterExpression LinqParameter => Cache.GetValue(Graph, _ => []).GetOrAdd(this, Create, this);

    private static Linq.ParameterExpression Create(INode _, ParameterNode node) => Linq.Expression.Parameter(node.Type.SystemType, node.Name);
}
