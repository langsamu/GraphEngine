// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

public class Unary(NodeWithGraph node) : Expression(node)
{
    public Expression Operand
    {
        get => this.Singular(UnaryOperand, Mapping(Expression.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryOperand, value);
    }

    public Type? Type
    {
        get => this.Singular(UnaryType, Mapping(Type.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(UnaryType, value);
    }

    public ExpressionType ExpressionType
    {
        get => this.Singular(UnaryExpressionType, Mapping(ExpressionType.Parse), throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(UnaryExpressionType, value);
    }

    public Method? Method
    {
        get => this.Singular(UnaryMethod, Mapping(Method.Parse), throwWhenMore: true);

        set => this.OverwriteNullable(UnaryMethod, value);
    }

    public override Linq.Expression LinqExpression => Linq.Expression.MakeUnary(
        ExpressionType.LinqExpressionType,
        Operand.LinqExpression,
        Type?.SystemType!,
        Method?.ReflectionMethod);

    public static Unary Create(NodeWithGraph node, Linq.ExpressionType type)
    {
        ArgumentNullException.ThrowIfNull(node);

        return type switch
        {
            Linq.ExpressionType.ArrayLength or
            Linq.ExpressionType.Convert or
            Linq.ExpressionType.ConvertChecked or
            Linq.ExpressionType.Decrement or
            Linq.ExpressionType.Increment or
            Linq.ExpressionType.IsFalse or
            Linq.ExpressionType.IsTrue or
            Linq.ExpressionType.Negate or
            Linq.ExpressionType.NegateChecked or
            Linq.ExpressionType.Not or
            Linq.ExpressionType.OnesComplement or
            Linq.ExpressionType.PostDecrementAssign or
            Linq.ExpressionType.PostIncrementAssign or
            Linq.ExpressionType.PreDecrementAssign or
            Linq.ExpressionType.PreIncrementAssign or
            Linq.ExpressionType.Quote or
            Linq.ExpressionType.TypeAs or
            Linq.ExpressionType.UnaryPlus or
            Linq.ExpressionType.Unbox => new Unary(node)
            {
                ExpressionType = ExpressionType.Create(type, node.Graph),
            },

            _ => throw new GraphEngineException($"{type} is not unary"),
        };
    }
}
