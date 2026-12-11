// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ClearDebugInfo
{
    public override Linq.Expression LinqExpression => Linq.Expression.ClearDebugInfo(Document.LinqDocument);
}
