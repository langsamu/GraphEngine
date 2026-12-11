// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Parameter(GraphWrapperNode node) : Expression(node)
{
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

    internal static new Parameter? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Parameter(node)
    };
}
