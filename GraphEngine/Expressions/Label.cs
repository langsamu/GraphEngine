// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Label(GraphWrapperNode node) : Expression(node)
{
    public Target Target
    {
        get => this.Singular(LabelTarget, Target.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(LabelTarget, value);
    }

    public Expression? DefaultValue
    {
        get => this.Singular(LabelDefaultValue, Expression.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(LabelDefaultValue, value);
    }

    public override Linq.Expression LinqExpression => Linq.Expression.Label(Target.LinqTarget, DefaultValue?.LinqExpression);
}
