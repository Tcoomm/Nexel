namespace Nexel.VmCodegen.UnitTests;

using Nexel.Ast;
using Nexel.Semantics;
using Nexel.Vm;
using Nexel.VmCodegen;

public sealed class CodegenTests
{
    private static readonly AstPosition Pos = new AstPosition(1, 1);

    public static TheoryData<Statement[], Instruction[]> MainInstructionCases =>
        new TheoryData<Statement[], Instruction[]>
        {
            {
                new Statement[]
                {
                    ExprStmt(Call("print", Bin(BinaryOperator.Add, Lit(10), Bin(BinaryOperator.Multiply, Lit(2), Lit(5))))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 10),
                    new Instruction(OpCode.Push, 2),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Mul),
                    new Instruction(OpCode.Add),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    ExprStmt(Call("print", Bin(
                        BinaryOperator.Add,
                        Unary(UnaryOperator.Negate, Bin(BinaryOperator.Divide, Lit(20), Lit(5))),
                        Unary(UnaryOperator.Plus, Bin(BinaryOperator.Modulo, Lit(17), Lit(5)))))),
                    ExprStmt(Call("print", Call("readInt"))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 20),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Div),
                    new Instruction(OpCode.Neg),
                    new Instruction(OpCode.Push, 17),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Mod),
                    new Instruction(OpCode.Add),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.ReadInt),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    ExprStmt(Call("print", Call("abs", Lit(-5)))),
                    ExprStmt(Call("print", Call("min", Lit(3), Lit(7)))),
                    ExprStmt(Call("print", Call("max", Lit(3), Lit(7)))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.Push, -5),
                    new Instruction(OpCode.Abs),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Push, 7),
                    new Instruction(OpCode.Min),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Push, 3),
                    new Instruction(OpCode.Push, 7),
                    new Instruction(OpCode.Max),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    BoolVar(Bool(true)),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.PushBool, 1),
                    new Instruction(OpCode.StoreLocal, 0),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    new IfStatement(Pos, Bool(false), Block(ExprStmt(Call("print", Lit(1)))), elseBlock: null),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.PushBool, 0),
                    new Instruction(OpCode.JumpIfFalse, 6),
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    new IfStatement(Pos, Bool(true), Block(ExprStmt(Call("print", Lit(1)))), Block(ExprStmt(Call("print", Lit(0))))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.PushBool, 1),
                    new Instruction(OpCode.JumpIfFalse, 7),
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Jump, 9),
                    new Instruction(OpCode.Push, 0),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    new WhileStatement(Pos, Bin(BinaryOperator.Greater, Lit(0), Lit(1)), Block()),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 0),
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Greater),
                    new Instruction(OpCode.JumpIfFalse, 7),
                    new Instruction(OpCode.Jump, 2),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    BoolVar(Bin(BinaryOperator.And, Bool(true), Bool(false))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.PushBool, 1),
                    new Instruction(OpCode.JumpIfFalse, 6),
                    new Instruction(OpCode.PushBool, 0),
                    new Instruction(OpCode.Jump, 7),
                    new Instruction(OpCode.PushBool, 0),
                    new Instruction(OpCode.StoreLocal, 0),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    BoolVar(Bin(BinaryOperator.Or, Bool(false), Bool(true))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.PushBool, 0),
                    new Instruction(OpCode.JumpIfTrue, 6),
                    new Instruction(OpCode.PushBool, 1),
                    new Instruction(OpCode.Jump, 7),
                    new Instruction(OpCode.PushBool, 1),
                    new Instruction(OpCode.StoreLocal, 0),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    BoolVar(Bin(BinaryOperator.Less, Lit(1), Lit(2))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Push, 2),
                    new Instruction(OpCode.Less),
                    new Instruction(OpCode.StoreLocal, 0),
                    new Instruction(OpCode.Return),
                }
            },
            {
                new Statement[]
                {
                    BoolVar(Unary(UnaryOperator.Not, Bool(false))),
                },
                new Instruction[]
                {
                    new Instruction(OpCode.PushBool, 0),
                    new Instruction(OpCode.Not),
                    new Instruction(OpCode.StoreLocal, 0),
                    new Instruction(OpCode.Return),
                }
            },
        };

    [Theory]
    [MemberData(nameof(MainInstructionCases), DisableDiscoveryEnumeration = true)]
    public void GenerateMainEmitsExpectedInstructions(Statement[] statements, Instruction[] expected)
    {
        VmProgram program = Generate(MainProgram(statements));
        VmFunction main = program.Functions[1];

        Assert.Equal(expected, program.Instructions.Skip(main.EntryPoint));
    }

    [Fact]
    public void GenerateEmptyMainEmitsEntryAndMainWithImplicitReturn()
    {
        ProgramNode ast = MainProgram();

        VmProgram program = Generate(ast);

        Assert.Equal(0, program.EntryFunctionIndex);
        Assert.Equal(0, program.GlobalCount);
        Assert.Equal(2, program.Functions.Count);

        VmFunction entry = program.Functions[0];
        VmFunction main = program.Functions[1];

        Assert.Equal("main", main.Name);
        Assert.Equal(0, main.ParameterCount);
        Assert.Equal(0, main.LocalCount);
        Assert.False(main.ReturnsValue);

        Instruction[] expected =
        {
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Return),
            new Instruction(OpCode.Return),
        };

        Assert.Equal(expected, program.Instructions);
        Assert.Equal(0, entry.EntryPoint);
        Assert.Equal(2, main.EntryPoint);
    }

    [Fact]
    public void GenerateIntExpressionStatementEmitsPopWhileVoidCallDoesNot()
    {
        FunctionDeclaration notify = new FunctionDeclaration(
            Pos,
            LangType.Void,
            "notify",
            Array.Empty<ParameterNode>(),
            Block(new ReturnStatement(Pos, null)));

        FunctionDeclaration main = new FunctionDeclaration(
            Pos,
            LangType.Void,
            "main",
            Array.Empty<ParameterNode>(),
            Block(
                ExprStmt(Bin(BinaryOperator.Add, Lit(7), Lit(3))),
                ExprStmt(Call("notify"))));

        ProgramNode ast = new ProgramNode(Pos, new Declaration[] { notify, main });
        VmProgram vmProgram = Generate(ast);

        VmFunction mainFn = vmProgram.Functions[2];
        IReadOnlyList<Instruction> mainBody = vmProgram.Instructions.Skip(mainFn.EntryPoint).ToList();

        Instruction[] expectedMain =
        {
            new Instruction(OpCode.Push, 7),
            new Instruction(OpCode.Push, 3),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.Pop),
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Return),
        };

        Assert.Equal(expectedMain, mainBody);
    }

    [Fact]
    public void GenerateSameVariableNameInNestedBlocksGetsDistinctLocalSlots()
    {
        Statement[] body =
        {
            LocalVar("x", Lit(1)),
            Block(
                LocalVar("x", Lit(2)),
                ExprStmt(Call("print", Var("x")))),
            ExprStmt(Call("print", Var("x"))),
        };

        VmProgram program = Generate(MainProgram(body));
        VmFunction main = program.Functions[1];

        Assert.Equal(2, main.LocalCount);

        Instruction[] expectedMain =
        {
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.StoreLocal, 0),
            new Instruction(OpCode.Push, 2),
            new Instruction(OpCode.StoreLocal, 1),
            new Instruction(OpCode.LoadLocal, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
        };

        Assert.Equal(expectedMain, program.Instructions.Skip(main.EntryPoint));
    }

    [Fact]
    public void GenerateGlobalInitializersEmittedInEntryBeforeCallMain()
    {
        VariableDeclaration g1 = new VariableDeclaration(Pos, LangType.Int, "first", Bin(BinaryOperator.Add, Lit(40), Lit(2)));
        VariableDeclaration g2 = new VariableDeclaration(Pos, LangType.Int, "second", Lit(10));
        FunctionDeclaration main = new FunctionDeclaration(
            Pos,
            LangType.Void,
            "main",
            Array.Empty<ParameterNode>(),
            Block(ExprStmt(Call("print", Var("first")))));

        ProgramNode ast = new ProgramNode(Pos, new Declaration[] { g1, main, g2 });
        VmProgram program = Generate(ast);

        Assert.Equal(2, program.GlobalCount);

        Instruction[] expectedEntry =
        {
            new Instruction(OpCode.Push, 40),
            new Instruction(OpCode.Push, 2),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.StoreGlobal, 0),
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.StoreGlobal, 1),
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Return),
        };

        VmFunction mainFn = program.Functions[1];
        Assert.Equal(expectedEntry, program.Instructions.Take(mainFn.EntryPoint));
    }

    [Fact]
    public void GenerateForwardFunctionCallResolvesIndexEntryPointAndLocalCount()
    {
        FunctionDeclaration main = new FunctionDeclaration(
            Pos,
            LangType.Void,
            "main",
            Array.Empty<ParameterNode>(),
            Block(ExprStmt(Call("print", Call("add", Lit(2), Lit(3))))));

        FunctionDeclaration add = new FunctionDeclaration(
            Pos,
            LangType.Int,
            "add",
            new[]
            {
                new ParameterNode(Pos, LangType.Int, "a"),
                new ParameterNode(Pos, LangType.Int, "b"),
            },
            Block(
                LocalVar("sum", Bin(BinaryOperator.Add, Var("a"), Var("b"))),
                new ReturnStatement(Pos, Var("sum"))));

        VmProgram program = Generate(new ProgramNode(Pos, new Declaration[] { main, add }));

        VmFunction addFn = program.Functions[2];
        Assert.Equal("add", addFn.Name);
        Assert.Equal(2, addFn.ParameterCount);
        Assert.Equal(3, addFn.LocalCount);
        Assert.True(addFn.ReturnsValue);

        Instruction[] expectedAdd =
        {
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.LoadLocal, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.StoreLocal, 2),
            new Instruction(OpCode.LoadLocal, 2),
            new Instruction(OpCode.Return),
        };

        Assert.Equal(expectedAdd, program.Instructions.Skip(addFn.EntryPoint));
    }

    [Fact]
    public void GenerateDoubleLiteralsAndBuiltinsPopulatesConstantsAndOpCodes()
    {
        FunctionDeclaration main = new FunctionDeclaration(
            Pos,
            LangType.Void,
            "main",
            Array.Empty<ParameterNode>(),
            new BlockStatement(
                Pos,
                new Statement[]
                {
                    new VariableDeclarationStatement(
                        Pos,
                        new VariableDeclaration(Pos, LangType.Double, "x", new DoubleLiteralExpression(Pos, 1.5))),
                    new AssignmentStatement(
                        Pos,
                        "x",
                        new DoubleLiteralExpression(Pos, 2.5),
                        AssignmentOperator.Add),
                    new ExpressionStatement(
                        Pos,
                        new CallExpression(Pos, "printDouble", new Expression[] { new VariableExpression(Pos, "x") })),
                    new ExpressionStatement(
                        Pos,
                        new CallExpression(
                            Pos,
                            "print",
                            new Expression[]
                            {
                                new CallExpression(Pos, "toInt", new Expression[] { new VariableExpression(Pos, "x") }),
                            })),
                }));

        ProgramNode ast = new ProgramNode(Pos, new Declaration[] { main });
        VmProgram program = Generate(ast);

        Assert.NotNull(program.DoubleConstants);
        Assert.Collection(
            program.DoubleConstants!,
            value => Assert.Equal(1.5, value, precision: 10),
            value => Assert.Equal(2.5, value, precision: 10));

        VmFunction mainFn = program.Functions[1];
        Instruction[] expected =
        {
            new Instruction(OpCode.PushDouble, 0),
            new Instruction(OpCode.StoreLocal, 0),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.PushDouble, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.StoreLocal, 0),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.PrintDouble),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.DoubleToInt),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
        };

        Assert.Equal(expected, program.Instructions.Skip(mainFn.EntryPoint));
    }

    private static VmProgram Generate(ProgramNode ast)
    {
        SemanticAnalyzer.Analyze(ast);
        return new VmCodeGenerator().Generate(ast);
    }

    private static ProgramNode MainProgram(params Statement[] statements)
    {
        FunctionDeclaration main = new FunctionDeclaration(
            Pos,
            LangType.Void,
            "main",
            Array.Empty<ParameterNode>(),
            new BlockStatement(Pos, statements));

        return new ProgramNode(Pos, new Declaration[] { main });
    }

    private static BlockStatement Block(params Statement[] statements) =>
        new BlockStatement(Pos, statements);

    private static VariableDeclarationStatement LocalVar(string name, Expression init) =>
        new VariableDeclarationStatement(Pos, new VariableDeclaration(Pos, LangType.Int, name, init));

    private static ExpressionStatement ExprStmt(Expression expr) =>
        new ExpressionStatement(Pos, expr);

    private static IntegerLiteralExpression Lit(int value) =>
        new IntegerLiteralExpression(Pos, value);

    private static VariableExpression Var(string name) =>
        new VariableExpression(Pos, name);

    private static UnaryExpression Unary(UnaryOperator op, Expression operand) =>
        new UnaryExpression(Pos, op, operand);

    private static BinaryExpression Bin(BinaryOperator op, Expression left, Expression right) =>
        new BinaryExpression(Pos, op, left, right);

    private static CallExpression Call(string name, params Expression[] args) =>
        new CallExpression(Pos, name, args);

    private static BooleanLiteralExpression Bool(bool value) =>
        new BooleanLiteralExpression(Pos, value);

    private static VariableDeclarationStatement BoolVar(Expression initializer) =>
        new VariableDeclarationStatement(Pos, new VariableDeclaration(Pos, LangType.Bool, "b", initializer));
}