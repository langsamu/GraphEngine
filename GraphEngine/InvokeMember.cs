// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class InvokeMember(GraphWrapperNode node) : Binder(node, Vocabulary.InvokeMember)
{
    internal override CallSiteBinder SystemBinder => CSharp.Binder.InvokeMember(
        CSharp.CSharpBinderFlags.None,
        Name,
        null,
        null,
        from a in Arguments select a.Info);
}
