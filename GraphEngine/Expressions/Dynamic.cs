// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Dynamic(NodeWithGraph node) : Expression(node)
{
    public Binder Binder
    {
        get => this.Singular(DynamicBinder, Mapping(Binder.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicBinder, value);
    }

    public Type ReturnType
    {
        get => this.Singular(DynamicReturnType, Mapping(Type.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DynamicReturnType, value);
    }

    public IList<Expression> Arguments => this.List(DynamicArguments, Identity, Mapping(Expression.Parse))!;

    public override Linq.Expression LinqExpression =>
        Linq.Expression.Dynamic(
            Binder.SystemBinder,
            ReturnType.SystemType,
            Arguments.LinqExpressions());
}
