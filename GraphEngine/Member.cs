// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Member(NodeWithGraph node) : Node(node)
{
    public Type Type
    {
        get => this.Singular(MemberType, Mapping(Type.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberType, value);
    }

    public string Name
    {
        get => this.Singular(MemberName, ValueMappings.As<string>, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(MemberName, value);
    }

    public MemberInfo ReflectionMember => Type.SystemType.GetMember(Name).Single();

    internal static Member Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new Member(node)
    };
}
