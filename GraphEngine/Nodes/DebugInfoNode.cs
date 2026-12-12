// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class DebugInfoNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.DebugInfo(Document.LinqDocument, StartLine, StartColumn, EndLine, EndColumn);
}
