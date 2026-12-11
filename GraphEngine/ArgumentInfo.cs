// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class ArgumentInfo
{
    internal CSharpArgumentInfo Info =>
        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null);
}
