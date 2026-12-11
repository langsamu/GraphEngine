// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine;

// TODO: Add overloads
// TODO: Create ConstructorInfo node
public class New(NodeWithGraph node) : Expression(node)
{
    public IList<Expression> Arguments => this.List(NewArguments, Identity, Mapping(Expression.Parse))!;

    public Type Type
    {
        get => this.Singular(NewType, Mapping(Type.Parse), throwWhenMissing: true, throwWhenMore: true)!;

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

    internal static new New Parse(NodeWithGraph node) => node switch
    {
        null => throw new ArgumentNullException(nameof(node)),
        _ => new New(node)
    };
}
