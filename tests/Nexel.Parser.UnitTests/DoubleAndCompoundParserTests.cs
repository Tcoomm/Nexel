namespace Nexel.Parser.UnitTests;

using System.Collections.Generic;

using Nexel.Ast;
using Nexel.Lexer;
using Nexel.Parser;

using Xunit;

public sealed class DoubleAndCompoundParserTests
{
    public static TheoryData<string> InvalidNumericAndCompoundSyntax =>
        new TheoryData<string>
        {
            "void main() { double x = 1.; }",
            "void main() { double x = .5; }",
            "void main() { int x = 1; x %= 2; }",
            "void main() { int x = 1; x += ; }",
            "void main() { int x = 1; for (int i += 1; i < 2; i += 1) { } }",
            "void main() { double x = 1e500; }",
        };

    [Fact]
    public void ParseDoubleFunctionGlobalLiteralAndCompoundAssignments()
    {
        string source = "double g = 1.5;\ndouble scale(double x) {\n    double res = x;\n    res += 2.5;\n    res -= 1.0;\n    res *= 2.0;\n    res /= 3.0;\n    for (int i = 0; i < 2; i += 1) {\n        res += 0.25;\n    }\n    return res;\n}\nvoid main() { }";

        ProgramNode program = Parse(source);
        Assert.Equal(3, program.Declarations.Count);

        VariableDeclaration global = Assert.IsType<VariableDeclaration>(program.Declarations[0]);
        Assert.Equal(LangType.Double, global.Type);
        Assert.Equal(1.5, Assert.IsType<DoubleLiteralExpression>(global.Initializer).Value);

        FunctionDeclaration scale = Assert.IsType<FunctionDeclaration>(program.Declarations[1]);
        Assert.Equal(LangType.Double, scale.ReturnType);
        Assert.Equal(LangType.Double, Assert.Single(scale.Parameters).Type);

        Assert.Equal(AssignmentOperator.Add, Assert.IsType<AssignmentStatement>(scale.Body.Statements[1]).Operator);
        Assert.Equal(AssignmentOperator.Subtract, Assert.IsType<AssignmentStatement>(scale.Body.Statements[2]).Operator);
        Assert.Equal(AssignmentOperator.Multiply, Assert.IsType<AssignmentStatement>(scale.Body.Statements[3]).Operator);
        Assert.Equal(AssignmentOperator.Divide, Assert.IsType<AssignmentStatement>(scale.Body.Statements[4]).Operator);

        ForStatement loop = Assert.IsType<ForStatement>(scale.Body.Statements[5]);
        Assert.Equal(AssignmentOperator.Add, loop.Step.Operator);
    }

    [Fact]
    public void ParseForInitializerCompoundAssignment()
    {
        ProgramNode program = Parse("void main() { int i = 0; for (i += 1; i < 5; i += 2) { } }");
        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
        ForStatement loop = Assert.IsType<ForStatement>(main.Body.Statements[1]);
        AssignmentStatement init = Assert.IsType<AssignmentStatement>(loop.Initializer);

        Assert.Equal(AssignmentOperator.Add, init.Operator);
        Assert.Equal(AssignmentOperator.Add, loop.Step.Operator);
    }

    [Theory]
    [MemberData(nameof(InvalidNumericAndCompoundSyntax))]
    public void ParseInvalidDoubleOrCompoundSyntax_ThrowsParserException(string source)
    {
        Assert.Throws<ParserException>(() => Parse(source));
    }

    private static ProgramNode Parse(string source)
    {
        IReadOnlyList<Token> tokens = new Lexer(source).Tokenize();
        return new global::Nexel.Parser.Parser(tokens).ParseProgram();
    }
}