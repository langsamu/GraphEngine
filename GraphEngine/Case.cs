// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Case(NodeWithGraph node) : Node(node)
{
    public Expression Body
    {
        get => this.Singular(CaseBody, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CaseBody, value);
    }

    public IList<Expression> TestValues => this.List(CaseTestValues, Identity, Mapping(Expression.Parse))!;

    public Linq.SwitchCase LinqSwitchCase => Linq.Expression.SwitchCase(Body.LinqExpression, TestValues.LinqExpressions());

    internal static Case Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new Case(node)
    };
}
