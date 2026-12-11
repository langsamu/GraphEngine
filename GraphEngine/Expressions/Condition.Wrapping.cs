// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Condition(GraphWrapperNode node, INode? type = default) : Expression(node, type)
{
    public Expression Test
    {
        get => this.Singular(ConditionTest, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionTest, value);
    }

    public Expression IfTrue
    {
        get => this.Singular(ConditionIfTrue, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfTrue, value);
    }

    public Expression IfFalse
    {
        get => this.Singular(ConditionIfFalse, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ConditionIfFalse, value);
    }

    public Type? Type
    {
        get => this.Singular(ConditionType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(ConditionType, value);
    }
}
