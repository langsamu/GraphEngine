// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ParameterNode
{
    private static readonly Dictionary<INode, Linq.ParameterExpression> Cache = [];

    public override Linq.Expression LinqExpression => LinqParameter;

    public Linq.ParameterExpression LinqParameter
    {
        get
        {
            if (!Cache.TryGetValue(this, out var param))
            {
                param = Cache[this] = Linq.Expression.Parameter(Type.SystemType, Name);
            }

            return param;
        }
    }
}
