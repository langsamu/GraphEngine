// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Bind(GraphWrapperNode node) : BaseBind(node, Vocabulary.Bind)
{
    public Expression Expression
    {
        get => this.Singular(BindExpression, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(BindExpression, value);
    }
}
