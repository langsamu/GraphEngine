// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class MemberNode
{
    public MemberInfo ReflectionMember => Type.SystemType.GetMember(Name).Single();
}
