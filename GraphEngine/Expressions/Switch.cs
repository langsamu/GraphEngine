// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Switch(NodeWithGraph node) : Expression(node)
{
    public Type? Type
    {
        get => this.Singular(SwitchType, Mapping(Type.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(SwitchType, value);
    }

    public Expression SwitchValue
    {
        get => this.Singular(SwitchSwitchValue, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(SwitchSwitchValue, value);
    }

    public Expression? DeafultBody
    {
        get => this.Singular(SwitchDefaultBody, Mapping(Expression.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(SwitchDefaultBody, value);
    }

    public Method? Comparison
    {
        get => this.Singular(SwitchComparison, Mapping(Method.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(SwitchComparison, value);
    }

    public IList<Case> Cases => this.List(SwitchCases, Identity, Mapping(Case.Parse))!;

    public override Linq.Expression LinqExpression => Linq.Expression.Switch(Type?.SystemType, SwitchValue.LinqExpression, DeafultBody?.LinqExpression, Comparison?.ReflectionMethod, Cases.Select(@case => @case.LinqSwitchCase));
}
