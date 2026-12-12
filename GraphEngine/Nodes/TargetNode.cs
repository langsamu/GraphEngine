// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TargetNode
{
    /// <summary>
    /// Holds the <see cref="LabelTarget"/> created for each target node, per graph, so that the same node in the same graph always gives the same label target and different graphs never share one.
    /// The graph is a weak key, so the entries of a graph are released together with it.
    /// </summary>
    private static readonly ConditionalWeakTable<IGraph, ConcurrentDictionary<INode, LabelTarget>> Cache = [];

    public LabelTarget LinqTarget => Cache.GetValue(Graph, _ => []).GetOrAdd(this, Create, this);

    private static LabelTarget Create(INode _, TargetNode node) => node switch
    {
        { Type.SystemType: { } type, Name: { } name } => Expression.Label(type, name),
        { Type.SystemType: { } type } => Expression.Label(type),
        { Name: { } name } => Expression.Label(name),
        _ => Expression.Label()
    };
}
