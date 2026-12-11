// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class SymbolDocument : GraphWrapperNode
{
    protected SymbolDocument(INode node, IGraph graph) : base(node, graph) { }

    public string FileName
    {
        get => this.Singular(SymbolDocumentFileName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(SymbolDocumentFileName, value);
    }

    public Guid? Language
    {
        get => this.Singular(SymbolDocumentLanguage, LocalValueMappings.AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentLanguage, value, LocalNodeMappings.FromGuid);
    }

    public Guid? LanguageVendor
    {
        get => this.Singular(SymbolDocumentLanguageVendor, LocalValueMappings.AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentLanguageVendor, value, LocalNodeMappings.FromGuid);
    }

    public Guid? DocumentType
    {
        get => this.Singular(SymbolDocumentDocumentType, LocalValueMappings.AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentDocumentType, value, LocalNodeMappings.FromGuid);
    }

    public static SymbolDocument Wrap(INode node, IGraph graph) => node switch
    {
        SymbolDocument { Graph: var nodeGraph } wrapper when ReferenceEquals(nodeGraph, graph) => wrapper,
        _ => new(node, graph)
    };

    public static SymbolDocument? Wrap(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => Wrap(node, node.Graph)
    };
}
