// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Add overloads
// TODO: Create ConstructorInfo node
public class New(GraphWrapperNode node) : Expression(node)
{
    public IList<Expression> Arguments => this.List(NewArguments, NodeMappings.From, Expression.Parse)!;

    public Type Type
    {
        get => this.Singular(NewType, Type.Parse, throwWhenMissing: true, throwWhenMore: true)!;

        set => this.Overwrite(NewType, value);
    }

    public override Linq.Expression LinqExpression => LinqNewExpression;

    internal Linq.NewExpression LinqNewExpression
    {
        get
        {
            var argumentExpressions = Arguments.LinqExpressions();
            var types = (from expression in argumentExpressions select expression.Type).ToArray();

            return Type.SystemType.GetConstructor(types) switch
            {
                { } constructor => Linq.Expression.New(
                    constructor,
                    argumentExpressions),

                null => throw new InvalidOperationException($"Constructor not found on {this}.")
            };
        }
    }

    internal static new New? Parse(GraphWrapperNode? node) => node switch
    {
        null => null,
        _ => new New(node)
    };
}
