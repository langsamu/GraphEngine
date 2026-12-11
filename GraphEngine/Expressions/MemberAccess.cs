// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract class MemberAccess(NodeWithGraph node, INode type) : Expression(node, type)
{
    public Expression? Expression
    {
        get => this.Singular(MemberAccessExpression, Mapping(Expression.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(MemberAccessExpression, value);
    }

    public string Name
    {
        get => this.Singular(MemberAccessName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberAccessName, value);
    }

    public Type? Type
    {
        get => this.Singular(MemberAccessType, Mapping(Type.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(MemberAccessType, value);
    }
}
