// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

public partial class TypeNode
{
    public Type SystemType
    {
        get
        {
            var t = System.Type.GetType(Name, throwOnError: true)!;

            if (t.IsGenericTypeDefinition)
            {
                return t.MakeGenericType([.. Arguments.Select(arg => arg.SystemType)]);
            }

            return t;
        }
    }
}
