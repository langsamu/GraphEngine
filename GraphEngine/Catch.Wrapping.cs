// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Catch(GraphWrapperNode node) : Node(node)
{
    public Type? Type
    {
        get => this.Singular(CatchType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CatchType, value);
    }

    public Expression Body
    {
        get => this.Singular(CatchBody, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CatchBody, value);
    }

    public Parameter? Variable
    {
        get => this.Singular(CatchVariable, Parameter.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CatchVariable, value);
    }

    public Expression? Filter
    {
        get => this.Singular(CatchFilter, Expression.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CatchFilter, value);
    }

    internal static Catch? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Catch(node)
    };
}
