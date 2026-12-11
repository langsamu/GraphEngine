// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class Node(GraphWrapperNode node) : GraphWrapperNode(node, node?.Graph ?? throw new ArgumentNullException(nameof(node)))
{
    protected Node(GraphWrapperNode node, INode? type = default) : this(node)
    {
        if (type is null)
        {
            return;
        }

        RdfType = type;
    }

    public INode? RdfType
    {
        get => this.Singular(Vocabulary.RdfType, ValueMappings.AsIs);

        set => this.OverwriteNullable(Vocabulary.RdfType, value);
    }

    protected static int AsInt(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return default;
        }

        if (node.NodeType != NodeType.Literal)
        {
            throw new InvalidOperationException($"{node} is not literal node");
        }

        if (!int.TryParse(((ILiteralNode)node).Value, out var i))
        {
            throw new InvalidOperationException($"{node} is not valid int");
        }

        return i;
    }

    protected static object? AsObject(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => node.AsObject()
    };

    protected static Guid? AsGuid(GraphWrapperNode? node)
    {
        if (node is null)
        {
            return null;
        }

        if (node.NodeType != NodeType.Uri)
        {
            throw new InvalidOperationException($"{node} is not uri node");
        }

        var uri = ((IUriNode)node).Uri;

        if (uri.Scheme != "urn")
        {
            throw new InvalidOperationException($"{uri} is not URN");
        }

        const string uuid = "uuid:";
        var path = uri.AbsolutePath;
        if (!path.StartsWith(uuid, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"{uri} is not UUID URN");
        }

        if (!Guid.TryParse(path.AsSpan(uuid.Length), out var g))
        {
            throw new InvalidOperationException($"{path} is not valid UUID");
        }

        return g;
    }

    protected static GraphWrapperNode NodeFromGuid(Guid? guid, IGraph graph) =>
        NodeMappings.From(new Uri($"urn:uuid:{guid}"), graph);
}
