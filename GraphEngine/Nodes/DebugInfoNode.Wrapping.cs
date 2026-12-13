// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class DebugInfoNode : ExpressionNode
{
    protected DebugInfoNode(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public SymbolDocumentNode Document
    {
        get => this.Singular(DebugInfoDocument, SymbolDocumentNode.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DebugInfoDocument, value);
    }

    public int StartLine
    {
        get => this.Singular(DebugInfoStartLine, LocalValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartLine, value, LocalNodeMappings.From);
    }

    public int StartColumn
    {
        get => this.Singular(DebugInfoStartColumn, LocalValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartColumn, value, LocalNodeMappings.From);
    }

    public int EndLine
    {
        get => this.Singular(DebugInfoEndLine, LocalValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndLine, value, LocalNodeMappings.From);
    }

    public int EndColumn
    {
        get => this.Singular(DebugInfoEndColumn, LocalValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndColumn, value, LocalNodeMappings.From);
    }

    public static new DebugInfoNode Wrap(INode node, IGraph graph) => node switch
    {
        DebugInfoNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
