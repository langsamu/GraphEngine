// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class MemberAccess : Expression
{
    protected MemberAccess(INode node, IGraph graph, INode type) : base(node, graph, type) { }

    public Expression? Expression
    {
        get => this.Singular(MemberAccessExpression, Expression.Choose, throwWhenMore: true);

        set => this.OverwriteNullable(MemberAccessExpression, value);
    }

    public string Name
    {
        get => this.Singular(MemberAccessName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberAccessName, value);
    }

    public Type? Type
    {
        get => this.Singular(MemberAccessType, Type.Wrap, throwWhenMore: true);

        set => this.OverwriteNullable(MemberAccessType, value);
    }
}
