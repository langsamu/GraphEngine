// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class SymbolDocument : Node
{
    protected SymbolDocument(INode node, IGraph graph) : base(node, graph) { }

    public string FileName
    {
        get => this.Singular(SymbolDocumentFileName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(SymbolDocumentFileName, value);
    }

    public Guid? Language
    {
        get => this.Singular(SymbolDocumentLanguage, AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentLanguage, value, NodeFromGuid);
    }

    public Guid? LanguageVendor
    {
        get => this.Singular(SymbolDocumentLanguageVendor, AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentLanguageVendor, value, NodeFromGuid);
    }

    public Guid? DocumentType
    {
        get => this.Singular(SymbolDocumentDocumentType, AsGuid, throwWhenMore: true);

        set => this.OverwriteNullable(SymbolDocumentDocumentType, value, NodeFromGuid);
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
