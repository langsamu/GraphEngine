// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Default : Expression
{
    protected Default(INode node, IGraph graph) : base(node, graph) { }

    public Type Type
    {
        get => this.Singular(DefaultType, Type.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DefaultType, value);
    }

    public static Default Wrap(INode node, IGraph graph) => node switch
    {
        Default { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
