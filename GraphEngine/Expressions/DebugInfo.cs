// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class DebugInfo
{
    public override Linq.Expression LinqExpression => Linq.Expression.DebugInfo(Document.LinqDocument, StartLine, StartColumn, EndLine, EndColumn);
}
