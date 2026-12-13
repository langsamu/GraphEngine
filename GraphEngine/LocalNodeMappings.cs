// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

internal static class LocalNodeMappings
{
    // Missing upstream: NodeMappings.From writes int as xsd:integer; it should write xsd:int so the CLR type round-trips.
    internal static GraphWrapperNode AsNode(object value, IGraph graph) =>
        value switch
        {
            int number => graph.CreateLiteralNode(number.ToString(CultureInfo.InvariantCulture), UriFactory.Create(XmlSpecsHelper.XmlSchemaDataTypeInt)).In(graph),
            var node => NodeMappings.From(node, graph).In(graph),
        };
}
