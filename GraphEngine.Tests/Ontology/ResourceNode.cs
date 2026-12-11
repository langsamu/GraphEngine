// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests.Ontology;

public partial class ResourceNode
{
    public Uri? Uri => NodeType == NodeType.Uri ? ((IUriNode)this).Uri : null;
}
