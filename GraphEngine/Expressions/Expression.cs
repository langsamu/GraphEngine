// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class Expression
{
    public abstract Linq.Expression LinqExpression { get; }
}
