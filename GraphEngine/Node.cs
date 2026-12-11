// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public abstract partial class Node(NodeWithGraph node) : NodeWithGraph(node, node?.Graph ?? throw new ArgumentNullException(nameof(node)))
{
    protected Node(NodeWithGraph node, INode? type = default) : this(node)
    {
        if (type is null)
        {
            return;
        }

        RdfType = type;
    }

    public INode? RdfType
    {
        get => Vocabulary.RdfType.ObjectOf(this);

        set => this.OverwriteNullable(Vocabulary.RdfType, value);
    }

    protected static int AsInt(NodeWithGraph node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (!(node.NodeType == NodeType.Literal && node is ILiteralNode literalNode))
        {
            throw new InvalidOperationException($"{node} is not literal node");
        }

        if (!int.TryParse(literalNode.Value, out var i))
        {
            throw new InvalidOperationException($"{node} is not valid int");
        }

        return i;
    }

    protected static object AsObject(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => node.AsObject()
    };

    protected static Guid? AsGuid(NodeWithGraph node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (!(node.NodeType == NodeType.Uri && node is IUriNode uriNode))
        {
            throw new InvalidOperationException($"{node} is not uri node");
        }

        var uri = uriNode.Uri;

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

    protected ICollection<T> Collection<T>(INode predicate, Func<NodeWithGraph, T> parser)
        where T : NodeWithGraph =>
        new Collection<T>(this, predicate, parser);

    protected static ValueMapping<T> Mapping<T>(Func<NodeWithGraph, T> parse) => node => node switch
    {
        null => default,
        _ => parse(node.In(node.Graph))
    };

    protected static GraphWrapperNode NodeFromGuid(Guid? guid, IGraph graph) =>
        NodeMappings.From(new Uri($"urn:uuid:{guid}"), graph);
}
