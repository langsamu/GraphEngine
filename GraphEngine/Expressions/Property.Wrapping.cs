// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Property(GraphWrapperNode node) : MemberAccess(node, Vocabulary.Property)
{
    public IList<Expression> Arguments => this.List(PropertyArguments, NodeMappings.From, Expression.Parse)!;
}
