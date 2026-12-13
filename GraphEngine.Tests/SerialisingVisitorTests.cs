// MIT License, Copyright 2020 Samu Lang

namespace GraphEngine.Tests;

[TestClass]
public class SerialisingVisitorTests
{
    [TestMethod]
    public void ArrayAccess()
    {
        var expression =
            Expression.ArrayAccess(
                Expression.Parameter(
                    typeof(int[])),
                Expression.Parameter(
                    typeof(int)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void ArrayIndex_index()
    {
        var expression =
            Expression.ArrayIndex(
                Expression.Parameter(
                    typeof(int[])),
                Expression.Parameter(
                    typeof(int)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void ArrayIndex_indexes()
    {
        var expression =
            Expression.ArrayIndex(
                Expression.Parameter(
                    typeof(int[])),
                [
                    Expression.Parameter(
                        typeof(int)),
                ]);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Binary()
    {
        var param = Expression.Parameter(typeof(int));
        var expression = Expression.Add(param, param);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void BinaryMethod()
    {
        var zero =
            Expression.Default(
                typeof(long));

        var expression =
            Expression.Add(
                zero,
                zero,
                typeof(SampleClass).GetMethod(nameof(SampleClass.Equal)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void BinaryLiftToNull()
    {
        var zero =
            Expression.Default(
                typeof(int?));

        var expression =
            Expression.LessThan(
                zero,
                zero,
                true,
                null);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void BinaryConversion()
    {
        var @object = typeof(object);
        var @null =
            Expression.Default(
                @object);

        var expression =
            Expression.Coalesce(
                @null,
                @null,
                Expression.Lambda(
                    @null,
                    Expression.Parameter(
                        @object)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Dynamic_InvokeMember()
    {
        var expression =
            Expression.Dynamic(
                CSharp.Binder.InvokeMember(
                    CSharpBinderFlags.None,
                    "ToString",
                    null,
                    null,
                    [
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                    ]),
                typeof(object),
                Expression.Constant(0L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Dynamic_BinaryOperation()
    {
        var expression =
            Expression.Dynamic(
                CSharp.Binder.BinaryOperation(
                    CSharpBinderFlags.None,
                    ExpressionType.Add,
                    null,
                    [
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                    ]),
                typeof(object),
                Expression.Constant(2L),
                Expression.Constant(3L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Empty()
    {
        var expression = Expression.Empty();

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Block_Expressions()
    {
        var expression =
            Expression.Block(
                Expression.Default(typeof(string)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Block_ExpressionsVariables()
    {
        var expression =
            Expression.Block(
                [
                    Expression.Parameter(
                        typeof(string)),
                ],
                [
                    Expression.Default(
                        typeof(string)),
                ]);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Block_TypeExpressions()
    {
        var expression =
            Expression.Block(
                typeof(object),
                Expression.Default(typeof(string)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Block_TypeExpressionsVariables()
    {
        var expression =
            Expression.Block(
                typeof(object),
                [
                    Expression.Parameter(
                        typeof(string)),
                ],
                [
                    Expression.Default(
                        typeof(string)),
                ]);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Break()
    {
        var expression = Expression.Break(
            Expression.Label(
                typeof(void)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.StaticMethod))!);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method_Arguments()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.StaticMethodWithArgument))!,
                Expression.Constant(0L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method_TypeArguments()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericStaticMethod))!.MakeGenericMethod(typeof(object)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method_TypeArguments_Arguments()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericStaticMethodWithArgument))!.MakeGenericMethod(typeof(object)),
                Expression.Constant(0L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method_Instance()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.InstanceMethod))!);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method_Instance_Arguments()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.InstanceMethodWithArgument))!,
                Expression.Constant(0L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method_Instance_TypeArguments()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericInstanceMethod))!.MakeGenericMethod(typeof(object)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Method_Instance_TypeArguments_Arguments()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.GenericInstanceMethodWithArgument))!.MakeGenericMethod(typeof(object)),
                Expression.Constant(0L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Type()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.StaticMethod),
                [],
                []);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Type_Arguments()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.StaticMethodWithArgument),
                [],
                [
                    Expression.Constant(0L),
                ]);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Type_TypeArguments()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.GenericStaticMethod),
                [
                    typeof(object),
                ],
                []);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Type_TypeArguments_Arguments()
    {
        var expression =
            Expression.Call(
                typeof(SampleClass),
                nameof(SampleClass.GenericStaticMethodWithArgument),
                [
                    typeof(object),
                ],
                [
                    Expression.Constant(0L),
                ]);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Default()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.InstanceMethod),
                [],
                []);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Default_Arguments()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.InstanceMethodWithArgument),
                [],
                [
                    Expression.Constant(0L),
                ]);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Default_TypeArguments()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.GenericInstanceMethod),
                [
                    typeof(object),
                ],
                []);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Call_Instance_TypeArgumentss_Arguments()
    {
        var expression =
            Expression.Call(
                Expression.New(
                    typeof(SampleClass)),
                nameof(SampleClass.GenericInstanceMethodWithArgument),
                [
                    typeof(object),
                ],
                [
                    Expression.Constant(0L),
                ]);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Condition()
    {
        var param = Expression.Parameter(typeof(bool));
        var expression = Expression.Condition(param, param, param);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void ConditionType()
    {
        var expression = Expression.Condition(
            Expression.Parameter(typeof(bool)),
            Expression.Parameter(typeof(SampleDerivedClass)),
            Expression.Parameter(typeof(SampleClass)),
            typeof(SampleClass));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void DebugInfo()
    {
        var expression =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty),
                1,
                1,
                1,
                1);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void DebugInfo_language()
    {
        var expression =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty,
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a5")),
                1,
                1,
                1,
                1);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void DebugInfo_language_vendor()
    {
        var expression =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty,
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a5"),
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a6")),
                1,
                1,
                1,
                1);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void DebugInfo_language_vendor_type()
    {
        var expression =
            Expression.DebugInfo(
                Expression.SymbolDocument(
                    string.Empty,
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a5"),
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a6"),
                    new Guid("61eac4f1-bb04-4197-a7bd-eb5749f343a7")),
                1,
                1,
                1,
                1);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void DebugInfo_clear()
    {
        var expression =
            Expression.ClearDebugInfo(
                Expression.SymbolDocument(
                    string.Empty));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Factorial()
    {
        var value = Expression.Parameter(typeof(int), "value");
        var result = Expression.Parameter(typeof(int), "result");
        var label = Expression.Label(typeof(int), "label");
        var one = Expression.Constant(1);
        var expression = Expression.Block(
            [result],
            Expression.Assign(
                result,
                one),
            Expression.Loop(
                Expression.Condition(
                    Expression.GreaterThan(
                        value,
                        one),
                    Expression.MultiplyAssign(
                        result,
                        Expression.PostDecrementAssign(
                            value)),
                    Expression.Break(
                        label,
                        result),
                    typeof(void)),
                label));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void IfThen()
    {
        var param = Expression.Parameter(typeof(bool));
        var expression = Expression.IfThen(param, param);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void IfThenElse()
    {
        var param = Expression.Parameter(typeof(bool));
        var expression = Expression.IfThenElse(param, param, param);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Lambda()
    {
        var expression =
            Expression.Lambda(Expression.Empty());

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void ListInit()
    {
        var expression =
            Expression.ListInit(
                Expression.New(
                    typeof(List<long>)),
                Expression.ElementInit(
                    typeof(List<long>).GetMethod("Add")!,
                    Expression.Constant(0L)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberAccess_field_expression()
    {
        var expression =
            Expression.Field(
                Expression.Parameter(typeof(SampleClass)),
                nameof(SampleClass.InstanceField));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberAccess_field_expression_type()
    {
        var expression =
            Expression.Field(
                Expression.Parameter(typeof(SampleDerivedClass)),
                typeof(SampleClass),
                nameof(SampleClass.InstanceField));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberAccess_field_type()
    {
        var expression =
            Expression.Field(
                null,
                typeof(SampleClass),
                nameof(SampleClass.StaticField));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberAccess_property_expression()
    {
        var expression =
            Expression.Property(
                Expression.Parameter(typeof(SampleClass)),
                nameof(SampleClass.InstanceProperty));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberAccess_property_expression_type()
    {
        var expression =
            Expression.Property(
                Expression.Parameter(typeof(SampleDerivedClass)),
                typeof(SampleClass),
                nameof(SampleClass.InstanceProperty));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberAccess_property_type()
    {
        var expression =
            Expression.Property(
                null,
                typeof(SampleClass),
                nameof(SampleClass.StaticProperty));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberAccess_property_expression_arguments()
    {
        var expression =
            Expression.Property(
                Expression.Parameter(typeof(SampleClass)),
                "Indexer",
                Expression.Parameter(typeof(int)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberInit_no_bindings()
    {
        var expression =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberInit_bind()
    {
        var expression =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)),
                Expression.Bind(
                    typeof(SampleClass).GetField(nameof(SampleClass.InstanceField))!,
                    Expression.Constant(string.Empty)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberInit_list_bind()
    {
        var expression =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)),
                Expression.ListBind(
                    typeof(SampleClass).GetProperty(nameof(SampleClass.ListProperty))!,
                    Expression.ElementInit(
                        typeof(List<long>).GetMethod("Add")!,
                        Expression.Constant(0L))));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void MemberInit_member_bind()
    {
        var expression =
            Expression.MemberInit(
                Expression.New(
                    typeof(SampleClass)),
                Expression.MemberBind(
                    typeof(SampleClass).GetField(nameof(SampleClass.ComplexField))!,
                    Expression.Bind(
                        typeof(SampleClass).GetField(nameof(SampleClass.InstanceField))!,
                        Expression.Constant(
                            string.Empty))));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void NewArrayBounds()
    {
        var expression =
            Expression.NewArrayBounds(
                typeof(long),
                Expression.Constant(0L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void NewArrayInit()
    {
        var expression =
            Expression.NewArrayInit(
                typeof(long),
                Expression.Constant(0L));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Parameter()
    {
        var expression = Expression.Parameter(typeof(object));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Parameter_with_name()
    {
        var expression = Expression.Parameter(typeof(object), "param");

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void ReferenceEqual()
    {
        var expression =
            Expression.ReferenceEqual(
                Expression.Parameter(
                    typeof(object)),
                Expression.Parameter(
                    typeof(object)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void ReferenceNotEqual()
    {
        var expression =
            Expression.ReferenceNotEqual(
                Expression.Parameter(
                    typeof(object)),
                Expression.Parameter(
                    typeof(object)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void RuntimeVariables()
    {
        var expression =
            Expression.RuntimeVariables(
                Expression.Parameter(
                    typeof(object)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Throw()
    {
        var expression =
            Expression.Throw(null);

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Throw_value()
    {
        var expression =
            Expression.Throw(
                Expression.New(
                    typeof(ArgumentException)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Throw_type()
    {
        var expression =
            Expression.Throw(
                null,
                typeof(Exception));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Throw_value_type()
    {
        var expression =
            Expression.Throw(
                Expression.New(
                    typeof(ArgumentException)),
                typeof(Exception));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Rethrow()
    {
        var expression =
            Expression.Rethrow();

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Rethrow_type()
    {
        var expression =
            Expression.Rethrow(
                typeof(Exception));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void TypeArguments()
    {
        var expression = Expression.Parameter(typeof(IEquatable<int>));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void TypeBinary_equal()
    {
        var expression =
            Expression.TypeEqual(
                Expression.Empty(),
                typeof(object));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void TypeBinary_is()
    {
        var expression =
            Expression.TypeIs(
                Expression.Empty(),
                typeof(object));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void Unary()
    {
        var expression = Expression.ArrayLength(Expression.Parameter(typeof(int[])));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void UnaryMethod()
    {
        var expression =
            Expression.Negate(
                Expression.Default(
                    typeof(bool)),
                typeof(SampleClass).GetMethod(nameof(SampleClass.StaticFunctionWithArgument)));

        ShouldRoundrip(expression);
    }

    [TestMethod]
    public void NullConstant()
    {
        ShouldRoundrip(Expression.Constant(null));
    }

    [TestMethod]
    public void NullConstantWithType()
    {
        ShouldRoundrip(Expression.Constant(null, typeof(string)));
    }

    [TestMethod]
    public void IntConstant()
    {
        ShouldRoundrip(Expression.Constant(1));
    }

    [TestMethod]
    public void LongConstant()
    {
        ShouldRoundrip(Expression.Constant(1L));
    }

    [TestMethod]
    public void StringConstant()
    {
        ShouldRoundrip(Expression.Constant("x"));
    }

    [TestMethod]
    public void UriConstant()
    {
        ShouldRoundrip(Expression.Constant(new Uri("urn:s")));
    }

    private static void ShouldRoundrip(Expression original)
    {
        using var g = new GraphEngine.Graph();
        var s = g.CreateBlankNode().In(g);

        new SerialisingVisitor(s).Visit(original);
        new CompressingTurtleWriter(WriterCompressionLevel.Medium).Save(g, Console.Out, true);
        Console.WriteLine();

        var processed = ExpressionNode.Choose(s)!.LinqExpression;
        Console.WriteLine(processed.GetDebugView());

        processed.Should().Be(original);
    }
}
