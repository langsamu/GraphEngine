// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Throw
{
    public override Linq.Expression LinqExpression =>
        Linq.Expression.Throw(
            Value?.LinqExpression,
            Type?.SystemType ?? typeof(void));
}
