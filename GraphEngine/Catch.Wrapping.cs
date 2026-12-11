// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Catch : GraphWrapperNode
{
    protected Catch(INode node, IGraph graph) : base(node, graph) { }

    public Type? Type
    {
        get => this.Singular(CatchType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CatchType, value);
    }

    public Expression Body
    {
        get => this.Singular(CatchBody, Expression.Choose, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CatchBody, value);
    }

    public Parameter? Variable
    {
        get => this.Singular(CatchVariable, Parameter.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(CatchVariable, value);
    }

    public Expression? Filter
    {
        get => this.Singular(CatchFilter, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(CatchFilter, value);
    }

    internal static Catch Wrap(INode node, IGraph graph) => node switch
    {
        Catch { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    internal static Catch? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
