namespace Nexel.VmCodegen.UnitTests;

using Nexel.Ast;
using Nexel.Semantics;
using Nexel.Vm;
using Nexel.VmCodegen;

using Xunit;

public sealed class DoubleAndCompoundCodegenTests
{
    private static readonly AstPosition Pos = new AstPosition(1, 1);

    [Fact]
    public void Generate_DoubleLiteralsAndBuiltins_PopulatesConstantsAndOpCodes()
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
        SemanticAnalyzer.Analyze(ast);
        VmProgram program = new VmCodeGenerator().Generate(ast);

        Assert.NotNull(program.DoubleConstants);
        Assert.Equal(new[] { 1.5, 2.5 }, program.DoubleConstants);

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
}