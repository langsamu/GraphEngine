// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class DebugInfo : Expression
{
    protected DebugInfo(INode node, IGraph graph, INode? type = default) : base(node, graph, type) { }

    public SymbolDocument Document
    {
        get => this.Singular(DebugInfoDocument, SymbolDocument.Wrap, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DebugInfoDocument, value);
    }

    public int StartLine
    {
        get => this.Singular(DebugInfoStartLine, LocalValueMappings.AsInt, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartLine, value);
    }

    public int StartColumn
    {
        get => this.Singular(DebugInfoStartColumn, LocalValueMappings.AsInt, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartColumn, value);
    }

    public int EndLine
    {
        get => this.Singular(DebugInfoEndLine, LocalValueMappings.AsInt, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndLine, value);
    }

    public int EndColumn
    {
        get => this.Singular(DebugInfoEndColumn, LocalValueMappings.AsInt, throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndColumn, value);
    }

    public static DebugInfo Wrap(INode node, IGraph graph) => node switch
    {
        DebugInfo { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };
}
