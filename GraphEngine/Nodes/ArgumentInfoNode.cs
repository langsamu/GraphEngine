// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class ArgumentInfoNode
{
    internal CSharpArgumentInfo Info =>
        CSharpArgumentInfo.Create(Name is null ? CSharpArgumentInfoFlags.None : CSharpArgumentInfoFlags.NamedArgument, Name);
}
