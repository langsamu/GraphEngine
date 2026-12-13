// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Graph
{
    private static readonly StaticRdfsReasoner Reasoner = new();

    static Graph()
    {
        using var schemaFull = new NonIndexedGraph();
        schemaFull.LoadFromEmbeddedResource("GraphEngine.Resources.Schema.ttl, GraphEngine");

        using var schemaClean = new NonIndexedGraph();
        schemaClean.Assert(
            schemaFull
                .GetTriplesWithPredicate(VDS.RDF.UriFactory.Create(OntologyHelper.PropertyDomain))
                .Where(t => !ExcludedClasses.Contains(t.Object)));

        Reasoner.Initialise(schemaClean);
    }

    private static IEnumerable<INode> ExcludedClasses
    {
        get
        {
            yield return BaseGoto;
            yield return BaseBind;
        }
    }

    // TODO: Inferred rdf:type triples are asserted into this graph and are never retracted. After the supporting triple is retracted (e.g. ConstantNode.Value = 1L then null), the inferred type stays. Inferred and asserted types cannot be told apart.
    private void Graph_TripleAsserted(object sender, TripleEventArgs args)
    {
        using var g = new NonIndexedGraph();
        g.Assert(args.Triple);
        Reasoner.Apply(g, this);
    }
}
