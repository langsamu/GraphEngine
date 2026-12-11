// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Target(GraphWrapperNode node) : Node(node)
{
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

    internal static Target? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Target(node)
    };
}
