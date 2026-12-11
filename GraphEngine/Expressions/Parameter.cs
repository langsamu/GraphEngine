// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Parameter(GraphWrapperNode node) : Expression(node)
{
    private static readonly Dictionary<INode, Linq.ParameterExpression> Cache = [];

    public Type Type
    {
        get => this.Singular(ParameterType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(ParameterType, value);
    }

    public string? Name
    {
        get => this.Singular(ParameterName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(ParameterName, value);
    }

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

    internal static new Parameter? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Parameter(node)
    };
}
