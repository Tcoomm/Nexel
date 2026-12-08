namespace Nexel.Semantics.UnitTests;

using Nexel.Ast;
using Nexel.Semantics;
using Nexel.TestSupport;

public sealed class NumericAndCompoundSemanticTests
{
    public static TheoryData<string> InvalidNumericAndCompoundPrograms =>
        new TheoryData<string>
        {
            { "int value = readInt(); void main() { }" },
            { "int value = 1; int next = value + 2; void main() { }" },
            { "int value = (3 + abs(1)); void main() { }" },
            "void main() { double x = 1; }",
            "void main() { int x = 1.5; }",
            "void main() { double x = 1.5 + 2; }",
            "void main() { double x = 5.0 % 2.0; }",
            "void main() { print(1.5); }",
            "void main() { printDouble(1); }",
            "void main() { double x = toDouble(true); }",
            "void main() { int x = toInt(false); }",
            "double f() { return 1; } void main() { }",
            "void main() { double x = 2.0; x += 1; }",
            "void main() { bool b = true; b += false; }",
            "void main() { bool b = true; b += true; }",
            "void main() { if (1.0) { } }",
            "void main() { bool b = 1.0 == 1; }",
            "void main() { bool b = true == false; }",
            "void main() { bool x = !1.0; }",
        };

    [Fact]
    public void AnalyzeValidDoubleAndCompoundProgramSucceeds()
    {
        string source = """
            double g = 2.5;

            double calc(double a, int b) {
                double x = a + toDouble(b);
                x += 1.5;
                x -= 0.5;
                x *= 2.0;
                x /= 3.0;
                if (x >= 0.0 && x != 1.0) {
                    printDouble(x);
                    print(toInt(x));
                }
                return x;
            }

            void main() {
                double v = readDouble();
                double r = calc(v, 2);
            }
            """;

        ProgramNode program = ParserTestSupport.Parse(source);
        SemanticAnalyzer.Analyze(program);

        VariableDeclaration global = Assert.IsType<VariableDeclaration>(program.Declarations[0]);
        FunctionDeclaration calc = Assert.IsType<FunctionDeclaration>(program.Declarations[1]);
        VariableDeclarationStatement local = Assert.IsType<VariableDeclarationStatement>(calc.Body.Statements[0]);
        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(calc.Body.Statements[1]);
        ReturnStatement result = Assert.IsType<ReturnStatement>(calc.Body.Statements[^1]);

        Assert.Equal(LangType.Double, global.Initializer.ResultType);
        Assert.NotNull(local.Declaration.Symbol);
        Assert.Same(local.Declaration.Symbol, assignment.Symbol);
        Assert.NotNull(result.Value);
        Assert.Equal(LangType.Double, result.Value!.ResultType);
    }

    [Theory]
    [MemberData(nameof(InvalidNumericAndCompoundPrograms))]
    public void AnalyzeInvalidNumericOrCompoundProgramThrowsSemanticException(string source)
    {
        ProgramNode program = ParserTestSupport.Parse(source);
        Assert.Throws<SemanticException>(() => SemanticAnalyzer.Analyze(program));
    }
}