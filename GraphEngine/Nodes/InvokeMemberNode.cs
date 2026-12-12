// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class InvokeMemberNode
{
    internal override CallSiteBinder SystemBinder => CSharp.Binder.InvokeMember(
        CSharp.CSharpBinderFlags.None,
        Name,
        null,
        null,
        from a in Arguments select a.Info);
}
