// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class NewArrayBoundsNode
{
    protected override NewArrayExpressionFactory FactoryMethod => Linq.Expression.NewArrayBounds;
}
