namespace Nexel.AcceptanceTests;

using Nexel.Lexer;
using Nexel.Parser;
using Nexel.Semantics;
using Nexel.Vm;

public sealed class InterpreterTests
{
    public static TheoryData<string, string, string> ExecuteProgramCases()
    {
        return new TheoryData<string, string, string>
        {
            { "void main() { }", "", "" },
            { "void main() { print(10 + 2 * 5); }", "", "20\n" },
            { "void main() { print((10 + 2) * 5); }", "", "60\n" },
            { "void main() { print(10 - 3 - 2); }", "", "5\n" },
            { "void main() { print(-5 + 8 % 3); }", "", "-3\n" },
            { "void main() { print(+7); }", "", "7\n" },
            { "void main() { print(20 / 4); }", "", "5\n" },
            { "void main() { 2 + 3; print(6); }", "", "6\n" },
            { "void main() { print(readInt() + 1); }", "7\n", "8\n" },
            { "void main() { print(1); print(2); }", "", "1\n2\n" },
        };
    }

    [Theory]
    [MemberData(nameof(ExecuteProgramCases))]
    [MemberData(nameof(NewFeaturesTests.Programs), MemberType = typeof(NewFeaturesTests))]
    [MemberData(nameof(ControlFlowTests.Programs), MemberType = typeof(ControlFlowTests))]
    [MemberData(nameof(DoubleAndCompoundTests.Programs), MemberType = typeof(DoubleAndCompoundTests))]
    public void ExecuteProgram(string source, string input, string expected)
    {
        Assert.Equal(expected, InterpreterTestRunner.Run(source, input));
    }

    [Fact]
    public void InvalidSyntaxThrowsParserException()
    {
        Assert.Throws<ParserException>(
            () => InterpreterTestRunner.Run("void main() { print(1 + ); }", ""));
    }

    [Fact]
    public void InvalidCharacterThrowsLexerException()
    {
        Assert.Throws<LexerException>(
            () => InterpreterTestRunner.Run("void main() { print(@); }", ""));
    }

    public static TheoryData<string, string> RuntimeErrors()
    {
        return new TheoryData<string, string>
        {
            { "void main() { print(10 / 0); }", "" },
            { "void main() { print(readInt()); }", "abc\n" },
        };
    }

    [Theory]
    [MemberData(nameof(NewFeaturesTests.InvalidPrograms), MemberType = typeof(NewFeaturesTests))]
    [MemberData(nameof(ControlFlowErrorTests.InvalidProgramData), MemberType = typeof(ControlFlowErrorTests))]
    [MemberData(nameof(DoubleAndCompoundTests.InvalidPrograms), MemberType = typeof(DoubleAndCompoundTests))]
    public void InvalidProgramThrowsSemanticException(string source)
    {
        Assert.Throws<SemanticException>(() => InterpreterTestRunner.Run(source));
    }

    [Theory]
    [MemberData(nameof(RuntimeErrors))]
    [MemberData(nameof(NewFeaturesTests.RuntimeErrors), MemberType = typeof(NewFeaturesTests))]
    [MemberData(nameof(DoubleAndCompoundTests.RuntimeErrors), MemberType = typeof(DoubleAndCompoundTests))]
    public void InvalidProgramThrowsVmException(string source, string input)
    {
        Assert.Throws<VmException>(() => InterpreterTestRunner.Run(source, input));
    }
}