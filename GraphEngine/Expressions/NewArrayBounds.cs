// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class NewArrayBounds
{
    protected override NewArrayExpressionFactory FactoryMethod => Linq.Expression.NewArrayBounds;
}
