// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArgumentInfoNode
{
    internal CSharpArgumentInfo Info =>
        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null);
}
