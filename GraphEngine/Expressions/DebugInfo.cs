// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class DebugInfo(NodeWithGraph node, INode? type = default) : Expression(node, type)
{
    public SymbolDocument Document
    {
        get => this.Singular(DebugInfoDocument, Mapping(n => new SymbolDocument(n)), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(DebugInfoDocument, value);
    }

    public int StartLine
    {
        get => this.Singular(DebugInfoStartLine, Mapping(AsInt), throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartLine, value);
    }

    public int StartColumn
    {
        get => this.Singular(DebugInfoStartColumn, Mapping(AsInt), throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoStartColumn, value);
    }

    public int EndLine
    {
        get => this.Singular(DebugInfoEndLine, Mapping(AsInt), throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndLine, value);
    }

    public int EndColumn
    {
        get => this.Singular(DebugInfoEndColumn, Mapping(AsInt), throwWhenMissing: true, throwWhenMore: true);

        set => this.Overwrite(DebugInfoEndColumn, value);
    }

    public override Linq.Expression LinqExpression => Linq.Expression.DebugInfo(Document.LinqDocument, StartLine, StartColumn, EndLine, EndColumn);
}
