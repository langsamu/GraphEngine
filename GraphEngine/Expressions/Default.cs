// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Default
{
    public override Linq.Expression LinqExpression => Linq.Expression.Default(Type.SystemType);
}
