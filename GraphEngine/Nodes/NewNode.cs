// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Nodes;

// TODO: Add overloads
// TODO: Create ConstructorInfo node
public partial class NewNode
{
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
}
