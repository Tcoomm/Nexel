namespace Nexel.AcceptanceTests;

using Nexel.Semantics;
using Nexel.Vm;

public sealed class DoubleAndCompoundTests
{
    public static TheoryData<string, string, string> Programs =>
        new TheoryData<string, string, string>
        {
            {
                """
                void main() {
                    double x = readDouble();
                    double y = x * toDouble(2);
                    printDouble(y);
                    print(toInt(y));
                }
                """,
                "1.75\n",
                "3.5\n3\n"
            },
            {
                """
                double g = 1.5;

                double scale(double x) {
                    return x * g;
                }

                void main() {
                    printDouble(scale(2.0));
                    print(toInt(-3.9));
                }
                """,
                "",
                "3\n-3\n"
            },
            {
                """
                void main() {
                    int x = 10;
                    x += 5;
                    x -= 3;
                    x *= 2;
                    x /= 4;
                    print(x);
                }
                """,
                "",
                "6\n"
            },
            {
                """
                void main() {
                    double x = 1.5;
                    x += 0.5;
                    x -= 1.0;
                    x *= 3.0;
                    x /= 2.0;
                    printDouble(x);
                }
                """,
                "",
                "1.5\n"
            },
            {
                """
                int x = 10;
                int calls = 0;

                int change() {
                    calls += 1;
                    x = 100;
                    return 2;
                }

                void main() {
                    x += change();
                    print(x);
                    print(calls);
                }
                """,
                "",
                "12\n1\n"
            },
            {
                """
                void main() {
                    int sum = 0;
                    for (int i = 0; i < 4; i += 1) {
                        sum += i;
                    }
                    print(sum);
                }
                """,
                "",
                "6\n"
            },
            {
                """
                void main() {
                    if (1.25 < 2.5 && 2.5 >= 2.5) {
                        print(1);
                    }
                    printDouble(5.0 / 2.0);
                }
                """,
                "",
                "1\n2.5\n"
            },
            { "void main() { printDouble(readDouble()); }", "1.25e2\n", "125\n" },
        };

    public static TheoryData<string> InvalidPrograms =>
        new TheoryData<string>
        {
            "void main() { double x = 1; }",
            "void main() { int x = 1.5; }",
            "void main() { double x = 1.5 + 2; }",
            "void main() { double x = 5.0 % 2.0; }",
            "void main() { print(1.5); }",
            "void main() { printDouble(1); }",
            "void main() { toDouble(true); }",
            "void main() { toInt(false); }",
            "double f() { return 1; } void main() { }",
            "void main() { double x = 2.0; x += 1; }",
            "void main() { bool b = true; b += false; }",
            "void main() { if (1.0) { } }",
            "void main() { bool b = 1.0 == 1; }",
            "void main() { bool x = !1.0; }",
            "double g = 1; void main() { }",
            "void main() { double x = 1.0; x = 1; }",
            "double f(double x) { return x; } void main() { f(1); }",
            "void main() { printDouble(); }",
        };

    public static TheoryData<string, string> RuntimeErrors =>
        new TheoryData<string, string>
        {
            { "void main() { print(toInt(2147483648.0)); }", "" },
            { "void main() { print(toInt(1.0 / 0.0)); }", "" },
            { "void main() { print(toInt(0.0 / 0.0)); }", "" },
            { "void main() { printDouble(readDouble()); }", "abc\n" },
            { "void main() { printDouble(readDouble()); }", "NaN\n" },
            { "void main() { printDouble(readDouble()); }", "Infinity\n" },
        };

    [Theory]
    [MemberData(nameof(Programs))]
    public void Execute_ValidProgram_ReturnsExpectedOutput(
        string source, string input, string expected)
    {
        Assert.Equal(expected, InterpreterTestRunner.Run(source, input));
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms))]
    public void Execute_InvalidProgram_ThrowsSemanticException(string source)
    {
        Assert.Throws<SemanticException>(
            () => InterpreterTestRunner.Run(source));
    }

    [Theory]
    [MemberData(nameof(RuntimeErrors))]
    public void Execute_InvalidValue_ThrowsVmException(
        string source, string input)
    {
        Assert.Throws<VmException>(
            () => InterpreterTestRunner.Run(source, input));
    }
}