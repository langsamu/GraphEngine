// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Typed
{
    protected Typed(INode node, IGraph graph, INode? type) : this(node, graph)
    {
        if (type is null)
        {
            return;
        }

        RdfType = type;
    }
}
