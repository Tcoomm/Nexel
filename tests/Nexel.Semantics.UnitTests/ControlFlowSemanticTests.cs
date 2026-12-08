namespace Nexel.Semantics.UnitTests;

using Nexel.Ast;
using Nexel.Semantics;
using Nexel.TestSupport;

public sealed class ControlFlowSemanticTests
{
    [Fact]
    public void AnalyzeForVariableShadowingBindsUsesToCorrectSymbols()
    {
        ProgramNode program = ParserTestSupport.Parse("void main() { int i = 10; for (int i = 0; i < 4; i += 1) { print(i); } print(i); }");
        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
        VariableDeclaration outer = Assert.IsType<VariableDeclarationStatement>(main.Body.Statements[0]).Declaration;
        ForStatement loop = Assert.IsType<ForStatement>(main.Body.Statements[1]);
        VariableDeclaration inner = Assert.IsType<VariableDeclarationStatement>(loop.Initializer).Declaration;
        BinaryExpression condition = Assert.IsType<BinaryExpression>(loop.Condition);
        VariableExpression conditionUse = Assert.IsType<VariableExpression>(condition.Left);
        CallExpression print = Assert.IsType<CallExpression>(Assert.IsType<ExpressionStatement>(main.Body.Statements[2]).Expression);
        VariableExpression outerUse = Assert.IsType<VariableExpression>(Assert.Single(print.Arguments));

        SemanticAnalyzer.Analyze(program);

        Assert.NotNull(inner.Symbol);
        Assert.NotNull(outer.Symbol);
        Assert.NotSame(outer.Symbol, inner.Symbol);
        Assert.Same(inner.Symbol, conditionUse.Symbol);
        Assert.Same(inner.Symbol, loop.Step.Symbol);
        Assert.Same(outer.Symbol, outerUse.Symbol);
    }

    [Fact]
    public void AnalyzeBooleanExpressionSetsResultTypes()
    {
        ProgramNode program = ParserTestSupport.Parse("void main() { bool b = 1 < 2 && !false; }");
        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
        VariableDeclaration declaration = Assert.IsType<VariableDeclarationStatement>(Assert.Single(main.Body.Statements)).Declaration;
        BinaryExpression expression = Assert.IsType<BinaryExpression>(declaration.Initializer);

        SemanticAnalyzer.Analyze(program);

        Assert.Equal(LangType.Bool, expression.ResultType);
        Assert.Equal(LangType.Bool, expression.Left.ResultType);
        Assert.Equal(LangType.Bool, expression.Right.ResultType);
    }
}