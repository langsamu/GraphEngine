// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ListInit(GraphWrapperNode node) : Expression(node)
{
    public New NewExpression
    {
        get => this.Singular(ListInitNewExpression, New.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ListInitNewExpression, value);
    }

    public IList<ElementInit> Initializers => this.List(ListInitInitializers, NodeMappings.From, ElementInit.Parse)!;
}
