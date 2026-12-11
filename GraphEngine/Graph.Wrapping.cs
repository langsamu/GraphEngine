// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Graph : WrapperGraph
{
    public Graph()
        : base()
    {
        AttachEventHandlers();
        TripleAsserted += Graph_TripleAsserted;
    }

    public Graph(IGraph g)
        : base(g)
    {
        Reasoner.Apply(this);
        TripleAsserted += Graph_TripleAsserted;
    }
}
