// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Ontology;

public partial class Resource
{
    public Uri? Uri => NodeType == NodeType.Uri ? ((IUriNode)this).Uri : null;
}
