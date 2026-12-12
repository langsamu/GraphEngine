// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TargetNode
{
    /// <summary>
    /// Holds the <see cref="Linq.LabelTarget"/> created for each target node, per graph, so that the same node in the same graph always gives the same label target and different graphs never share one.
    /// The graph is a weak key, so the entries of a graph are released together with it.
    /// </summary>
    private static readonly ConditionalWeakTable<IGraph, ConcurrentDictionary<INode, Linq.LabelTarget>> Cache = [];

    public Linq.LabelTarget LinqTarget => Cache.GetValue(Graph, _ => []).GetOrAdd(this, Create, this);

    private static Linq.LabelTarget Create(INode _, TargetNode node) => node switch
    {
        { Type.SystemType: { } type, Name: { } name } => Linq.Expression.Label(type, name),
        { Type.SystemType: { } type } => Linq.Expression.Label(type),
        { Name: { } name } => Linq.Expression.Label(name),
        _ => Linq.Expression.Label()
    };
}
