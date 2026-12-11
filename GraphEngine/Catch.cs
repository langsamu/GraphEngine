// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Catch(NodeWithGraph node) : Node(node)
{
    public Type? Type
    {
        get => this.Singular(CatchType, Mapping(Type.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(CatchType, value);
    }

    public Expression Body
    {
        get => this.Singular(CatchBody, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(CatchBody, value);
    }

    public Parameter? Variable
    {
        get => this.Singular(CatchVariable, Mapping(Parameter.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(CatchVariable, value);
    }

    public Expression? Filter
    {
        get => this.Singular(CatchFilter, Mapping(Expression.Parse), throwWhenMore: true);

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

    internal static Catch Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new Catch(node)
    };
}
