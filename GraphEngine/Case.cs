// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Case(GraphWrapperNode node) : Node(node)
{
    public Expression Body
    {
        get => this.Singular(CaseBody, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CaseBody, value);
    }

    public IList<Expression> TestValues => this.List(CaseTestValues, NodeMappings.From, Expression.Parse)!;

    public Linq.SwitchCase LinqSwitchCase => Linq.Expression.SwitchCase(Body.LinqExpression, TestValues.LinqExpressions());

    internal static Case? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Case(node)
    };
}
