// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public partial class Type
{
    public System.Type SystemType
    {
        get
        {
            var t = System.Type.GetType(Name) ?? throw new InvalidOperationException($"Type {Name} not found.");

            if (t.IsGenericTypeDefinition)
            {
                return t.MakeGenericType([.. Arguments.Select(arg => arg.SystemType)]);
            }

            return t;
        }
    }
}
