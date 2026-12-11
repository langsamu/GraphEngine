// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

internal static class LocalNodeMappings
{
    internal static GraphWrapperNode FromGuid(Guid? guid, IGraph graph) =>
        NodeMappings.From(new Uri($"urn:uuid:{guid}"), graph);
}
