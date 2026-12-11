// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Target(GraphWrapperNode node) : Node(node)
{
    private static readonly Dictionary<INode, Linq.LabelTarget> Cache = [];

    public Type? Type
    {
        get => this.Singular(TargetType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(TargetType, value);
    }

    public string? Name
    {
        get => this.Singular(TargetName, ValueMappings.As<string>, throwWhenMore: true);

        set => this.OverwriteNullable(TargetName, value);
    }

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

    internal static Target? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Target(node)
    };
}
