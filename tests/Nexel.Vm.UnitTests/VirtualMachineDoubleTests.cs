namespace Nexel.Vm.UnitTests;

using System.Globalization;

using Xunit;

public sealed class VirtualMachineDoubleTests
{
    public static TheoryData<string> InvalidDoubleInputs =>
        new TheoryData<string>
        {
            "abc",
            "NaN",
            "Infinity",
            "-Infinity",
            "1,5",
            "1,000.5",
        };

    public static TheoryData<double> OutOfRangeOrNonFiniteDoublesForToInt =>
        new TheoryData<double>
        {
            2147483648.0,
            -2147483649.0,
            double.NaN,
            double.PositiveInfinity,
            double.NegativeInfinity,
        };

    [Fact]
    public void DoubleArithmeticAndComparisons_ExecuteCorrectly()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.PushDouble, 0),
            new Instruction(OpCode.PushDouble, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.PrintDouble),
            new Instruction(OpCode.PushDouble, 0),
            new Instruction(OpCode.PushDouble, 1),
            new Instruction(OpCode.Less),
            new Instruction(OpCode.JumpIfFalse, 10),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(
            instructions,
            new[] { entry },
            GlobalCount: 0,
            EntryFunctionIndex: 0,
            DoubleConstants: new[] { 1.25, 2.5 });

        Assert.Equal("3.75\n1\n", RunProgram(program));
    }

    [Fact]
    public void DoubleToIntAndIntToDouble_ConvertAndValidateBounds()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.Push, int.MaxValue),
            new Instruction(OpCode.IntToDouble),
            new Instruction(OpCode.PrintDouble),
            new Instruction(OpCode.PushDouble, 0),
            new Instruction(OpCode.DoubleToInt),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(
            instructions,
            new[] { entry },
            GlobalCount: 0,
            EntryFunctionIndex: 0,
            DoubleConstants: new[] { -3.9 });

        Assert.Equal("2147483647\n-3\n", RunProgram(program));
    }

    [Fact]
    public void ReadDoubleAndPrintDouble_IgnoreCustomCulture()
    {
        CultureInfo culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NumberDecimalSeparator = ",";
        culture.NumberFormat.NegativeSign = "~";

        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.ReadDouble),
            new Instruction(OpCode.PrintDouble),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 0, EntryFunctionIndex: 0);
        using StringReader input = new StringReader("-2.5\n");
        using StringWriter output = new StringWriter(culture);

        new VirtualMachine().Execute(program, input, output);

        Assert.Equal("-2.5" + Environment.NewLine, output.ToString());
    }

    [Theory]
    [MemberData(nameof(InvalidDoubleInputs))]
    public void ReadDouble_InvalidOrNonFiniteInput_ThrowsVmException(string inputLine)
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.ReadDouble),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 0, EntryFunctionIndex: 0);
        Assert.Throws<VmException>(() => RunProgram(program, inputLine + "\n"));
    }

    [Theory]
    [MemberData(nameof(OutOfRangeOrNonFiniteDoublesForToInt))]
    public void DoubleToInt_NonFiniteOrOutOfRange_ThrowsVmException(double value)
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.PushDouble, 0),
            new Instruction(OpCode.DoubleToInt),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(
            instructions,
            new[] { entry },
            GlobalCount: 0,
            EntryFunctionIndex: 0,
            DoubleConstants: new[] { value });

        Assert.Throws<VmException>(() => RunProgram(program));
    }

    [Fact]
    public void InvalidDoubleConstantIndex_ThrowsVmException()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.PushDouble, 0),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 0, EntryFunctionIndex: 0);
        Assert.Throws<VmException>(() => RunProgram(program));
    }

    [Fact]
    public void IncompatibleOperandTypes_ThrowsVmException()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.PushDouble, 0),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(
            instructions,
            new[] { entry },
            GlobalCount: 0,
            EntryFunctionIndex: 0,
            DoubleConstants: new[] { 1.5 });

        Assert.Throws<VmException>(() => RunProgram(program));
    }

    private static string RunProgram(VmProgram program, string input = "")
    {
        using StringReader reader = new StringReader(input);
        using StringWriter writer = new StringWriter();

        new VirtualMachine().Execute(program, reader, writer);

        return writer.ToString().Replace("\r\n", "\n");
    }
}