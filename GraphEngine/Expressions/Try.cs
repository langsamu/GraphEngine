// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Try(NodeWithGraph node) : Expression(node)
{
    public Type? Type
    {
        get => this.Singular(TryType, Mapping(Type.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(TryType, value);
    }

    public Expression Body
    {
        get => this.Singular(TryBody, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(TryBody, value);
    }

    public Expression? Finally
    {
        get => this.Singular(TryFinally, Mapping(Expression.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(TryFinally, value);
    }

    public Expression? Fault
    {
        get => this.Singular(TryFault, Mapping(Expression.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(TryFault, value);
    }

    public IList<Catch> Handlers => this.List(TryHandlers, Identity, Mapping(Catch.Parse))!;

    public override Linq.Expression LinqExpression => Linq.Expression.MakeTry(
        Type?.SystemType,
        Body.LinqExpression,
        Finally?.LinqExpression,
        Fault?.LinqExpression,
        from h in Handlers select h.LinqCatchBlock);
}
