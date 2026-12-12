// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

internal sealed class ExpressionAssertions(Expression expression, AssertionChain chain) : ReferenceTypeAssertions<Expression, ExpressionAssertions>(expression, chain)
{
    protected override string Identifier => "expression";

    internal AndConstraint<ExpressionAssertions> Be(Expression expected, string because = "", params object[] becauseArgs)
    {
        this.CurrentAssertionChain
            .BecauseOf(because, becauseArgs)
            .ForCondition(ExpressionTreeToolkit.ExpressionEqualityComparer.Default.Equals(this.Subject, expected))
            .FailWith("Expected {context:expression} to be equal to {0}{reason}, but {1} was not.", expected, this.Subject);

        return new AndConstraint<ExpressionAssertions>(this);
    }
}
