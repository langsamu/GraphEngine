// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Block(NodeWithGraph node) : Expression(node)
{
    public Type? Type
    {
        get => this.Singular(BlockType, Mapping(Type.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(BlockType, value);
    }

    public IList<Expression> Expressions => this.List(BlockExpressions, Identity, Mapping(Expression.Parse))!;

    public IList<Parameter> Variables => this.List(BlockVariables, Identity, Mapping(Parameter.Parse))!;

    public override Linq.Expression LinqExpression => (type: Type, empty: Variables.Count == 0) switch
    {
        (type: not null, _) => Linq.Expression.Block(
            Type.SystemType,
            from e in Variables select e.LinqParameter,
            Expressions.LinqExpressions()),

        (_, empty: true) => Linq.Expression.Block(
            Expressions.LinqExpressions().ToArray()),

        _ => Linq.Expression.Block(
            from e in Variables select e.LinqParameter,
            Expressions.LinqExpressions()),
    };
}
