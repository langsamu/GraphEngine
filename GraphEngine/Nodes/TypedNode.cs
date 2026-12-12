// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypedNode
{
    protected TypedNode(INode node, IGraph graph, INode? type) : this(node, graph)
    {
        if (type is null)
        {
            return;
        }

        RdfType.Add(type);
    }
}
