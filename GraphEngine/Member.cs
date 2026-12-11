// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Member(GraphWrapperNode node) : Node(node)
{
    public Type Type
    {
        get => this.Singular(MemberType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberType, value);
    }

    public string Name
    {
        get => this.Singular(MemberName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberName, value);
    }

    public MemberInfo ReflectionMember => Type.SystemType.GetMember(Name).Single();

    internal static Member? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Member(node)
    };
}
