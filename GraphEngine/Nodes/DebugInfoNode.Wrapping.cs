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
        get => this.Singular(DebugInfoStartLine, ValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartLine, value);
    }

    public int StartColumn
    {
        get => this.Singular(DebugInfoStartColumn, ValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartColumn, value);
    }

    public int EndLine
    {
        get => this.Singular(DebugInfoEndLine, ValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndLine, value);
    }

    public int EndColumn
    {
        get => this.Singular(DebugInfoEndColumn, ValueMappings.As<int>, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndColumn, value);
    }

    public static new DebugInfoNode Wrap(INode node, IGraph graph) => node switch
    {
        DebugInfoNode { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
