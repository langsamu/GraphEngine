// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TargetNode
{
    private static readonly Dictionary<INode, Linq.LabelTarget> Cache = [];

    public Linq.LabelTarget LinqTarget
    {
        get
        {
            if (!Cache.TryGetValue(this, out var label))
            {
                Cache[this] = label = this switch
                {
                    { Type: not null, Name: not null } => Linq.Expression.Label(Type.SystemType, Name),
                    { Type: not null } => Linq.Expression.Label(Type.SystemType),
                    { Name: not null } => Linq.Expression.Label(Name),
                    _ => Linq.Expression.Label()
                };
            }

            return label;
        }
    }
}
