// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Add overloads
public class ListInit(NodeWithGraph node) : Expression(node)
{
    public New NewExpression
    {
        get => this.Singular(ListInitNewExpression, Mapping(New.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ListInitNewExpression, value);
    }

    public IList<ElementInit> Initializers => this.List(ListInitInitializers, Identity, Mapping(ElementInit.Parse))!;

    public override Linq.Expression LinqExpression =>
        Linq.Expression.ListInit(
            NewExpression.LinqNewExpression,
            from i in Initializers select i.LinqElementInit);
}
