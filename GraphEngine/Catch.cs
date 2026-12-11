// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Catch(GraphWrapperNode node) : Node(node)
{
    public Type? Type
    {
        get => this.Singular(CatchType, Type.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CatchType, value);
    }

    public Expression Body
    {
        get => this.Singular(CatchBody, Expression.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CatchBody, value);
    }

    public Parameter? Variable
    {
        get => this.Singular(CatchVariable, Parameter.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CatchVariable, value);
    }

    public Expression? Filter
    {
        get => this.Singular(CatchFilter, Expression.Parse, throwWhenMore: true);

        set => this.OverwriteNullable(CatchFilter, value);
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

    internal static Catch? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new Catch(node)
    };
}
