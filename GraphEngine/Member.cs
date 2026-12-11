// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Member
{
    public MemberInfo ReflectionMember => Type.SystemType.GetMember(Name).Single();
}
