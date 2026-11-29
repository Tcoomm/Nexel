namespace Nexel.Semantics.UnitTests;

using System.Collections.Generic;

using Nexel.Ast;
using Nexel.Lexer;
using Nexel.Semantics;

public sealed class NumericAndCompoundSemanticTests
{
    public static TheoryData<string> InvalidNumericAndCompoundPrograms =>
        new TheoryData<string>
        {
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
            "void main() { double x = !1.0; }",
        };

    [Fact]
    public void Analyze_ValidDoubleAndCompoundProgram_Succeeds()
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

        ProgramNode program = Parse(source);
        SemanticAnalyzer.Analyze(program);
    }

    [Theory]
    [MemberData(nameof(InvalidNumericAndCompoundPrograms))]
    public void Analyze_InvalidNumericOrCompoundProgram_ThrowsSemanticException(string source)
    {
        ProgramNode program = Parse(source);
        Assert.Throws<SemanticException>(() => SemanticAnalyzer.Analyze(program));
    }

    private static ProgramNode Parse(string source)
    {
        IReadOnlyList<Token> tokens = new Lexer(source).Tokenize();
        return new global::Nexel.Parser.Parser(tokens).ParseProgram();
    }
}