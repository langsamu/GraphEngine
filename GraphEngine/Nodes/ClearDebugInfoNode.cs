// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ClearDebugInfoNode
{
    public override Linq.Expression LinqExpression => Linq.Expression.ClearDebugInfo(Document.LinqDocument);
}
