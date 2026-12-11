// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Dynamic : Expression
{
    protected Dynamic(INode node, IGraph graph) : base(node, graph) { }

    public Binder Binder
    {
        get => this.Singular(DynamicBinder, Binder.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicBinder, value);
    }

    public Type ReturnType
    {
        get => this.Singular(DynamicReturnType, Type.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicReturnType, value);
    }

    public IList<Expression> Arguments => this.List(DynamicArguments, NodeMappings.From, Expression.Choose)!;

    public static Dynamic Wrap(INode node, IGraph graph) => node switch
    {
        Dynamic { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
