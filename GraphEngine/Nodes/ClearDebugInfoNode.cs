// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ClearDebugInfoNode
{
    public override Expression LinqExpression => Expression.ClearDebugInfo(Document.LinqDocument);
}
