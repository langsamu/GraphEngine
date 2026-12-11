// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Catch(NodeWithGraph node) : Node(node)
{
    public Type? Type
    {
        get => GetOptional(CatchType, Type.Parse);

        set => SetOptional(CatchType, value);
    }

    public Expression Body
    {
        get => GetRequired(CatchBody, Expression.Parse);

        set => SetRequired(CatchBody, value);
    }

    public Parameter? Variable
    {
        get => GetOptional(CatchVariable, Parameter.Parse);

        set => SetOptional(CatchVariable, value);
    }

    public Expression? Filter
    {
        get => GetOptional(CatchFilter, Expression.Parse);

        set => SetOptional(CatchFilter, value);
    }

    public Linq.CatchBlock LinqCatchBlock => this switch
    {
        Catch { Type.SystemType: { } type } => Linq.Expression.MakeCatchBlock(
            type,
            Variable?.LinqParameter,
            Body.LinqExpression,
            Filter?.LinqExpression),

        Catch { Variable.LinqParameter: { } variable } => Linq.Expression.MakeCatchBlock(
            variable.Type,
            variable,
            Body.LinqExpression,
            Filter?.LinqExpression),

        _ => throw new InvalidOperationException($"{this} needs a {nameof(Type)} or a {nameof(Variable)}.")
    };

    internal static Catch Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new Catch(node)
    };
}
