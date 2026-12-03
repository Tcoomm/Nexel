namespace Nexel.Vm.UnitTests;

public sealed class VirtualMachineTests
{
    public static TheoryData<OpCode, int, int, string> ArithmeticCases =>
        new TheoryData<OpCode, int, int, string>
        {
            { OpCode.Add, 10, 2, "12" },
            { OpCode.Sub, 10, 3, "7" },
            { OpCode.Mul, 10, 5, "50" },
            { OpCode.Div, 20, 5, "4" },
            { OpCode.Mod, 17, 5, "2" },
        };

    [Fact]
    public void PushShouldPlaceValueOnStack()
    {
        VirtualMachine virtualMachine = new VirtualMachine();
        StringWriter output = new StringWriter();

        List<Instruction> program = new List<Instruction>
        {
            new Instruction(OpCode.Push, 42),
            new Instruction(OpCode.Print),
        };

        virtualMachine.Execute(program, new StringReader(string.Empty), output);

        Assert.Equal("42" + Environment.NewLine, output.ToString());
    }

    [Theory]
    [MemberData(nameof(ArithmeticCases))]
    public void ArithmeticUsesCorrectOperandOrder(OpCode opCode, int left, int right, string expected)
    {
        string output = ExecuteAndGetOutput(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, left),
                new Instruction(OpCode.Push, right),
                new Instruction(opCode),
                new Instruction(OpCode.Print),
            });

        Assert.Equal(expected + Environment.NewLine, output);
    }

    [Fact]
    public void NegShouldNegateValue()
    {
        string output = ExecuteAndGetOutput(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 5),
                new Instruction(OpCode.Neg),
                new Instruction(OpCode.Print),
            });

        Assert.Equal("-5" + Environment.NewLine, output);
    }

    [Fact]
    public void PopShouldRemoveValueFromStack()
    {
        string output = ExecuteAndGetOutput(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 7),
                new Instruction(OpCode.Push, 42),
                new Instruction(OpCode.Pop),
                new Instruction(OpCode.Print),
            });

        Assert.Equal("7" + Environment.NewLine, output);
    }

    [Fact]
    public void InputShouldReadInteger()
    {
        string output = ExecuteAndGetOutput(
            new List<Instruction>
            {
                new Instruction(OpCode.ReadInt),
                new Instruction(OpCode.Push, 1),
                new Instruction(OpCode.Add),
                new Instruction(OpCode.Print),
            },
            "7" + Environment.NewLine);

        Assert.Equal("8" + Environment.NewLine, output);
    }

    [Fact]
    public void PrintShouldWriteOneLine()
    {
        string output = ExecuteAndGetOutput(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 123),
                new Instruction(OpCode.Print),
            });

        Assert.Equal("123" + Environment.NewLine, output);
    }

    [Fact]
    public void CompoundExpressionShouldProduceTwenty()
    {
        string output = ExecuteAndGetOutput(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 10),
                new Instruction(OpCode.Push, 2),
                new Instruction(OpCode.Push, 5),
                new Instruction(OpCode.Mul),
                new Instruction(OpCode.Add),
                new Instruction(OpCode.Print),
            });

        Assert.Equal("20" + Environment.NewLine, output);
    }

    [Fact]
    public void EmptyProgramShouldCompleteSuccessfully()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        virtualMachine.Execute(
            new List<Instruction>(),
            new StringReader(string.Empty),
            new StringWriter());
    }

    [Fact]
    public void MultiplePrintShouldWriteSeparateLines()
    {
        string output = ExecuteAndGetOutput(
            new List<Instruction>
            {
                new Instruction(OpCode.Push, 10),
                new Instruction(OpCode.Print),
                new Instruction(OpCode.Push, 20),
                new Instruction(OpCode.Print),
            });

        Assert.Equal(
            "10" + Environment.NewLine + "20" + Environment.NewLine,
            output);
    }

    [Fact]
    public void BinaryInstructionShouldThrowOnStackUnderflow()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        List<Instruction> program = new List<Instruction>
        {
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.Add),
        };

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                program,
                new StringReader(string.Empty),
                new StringWriter()));
    }

    [Fact]
    public void DivShouldThrowOnZero()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        List<Instruction> program = new List<Instruction>
        {
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.Push, 0),
            new Instruction(OpCode.Div),
        };

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                program,
                new StringReader(string.Empty),
                new StringWriter()));
    }

    [Fact]
    public void ModShouldThrowOnZero()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        List<Instruction> program = new List<Instruction>
        {
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.Push, 0),
            new Instruction(OpCode.Mod),
        };

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                program,
                new StringReader(string.Empty),
                new StringWriter()));
    }

    [Fact]
    public void InputShouldThrowOnEndOfInput()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                new List<Instruction> { new Instruction(OpCode.ReadInt) },
                new StringReader(string.Empty),
                new StringWriter()));
    }

    [Fact]
    public void InputShouldThrowOnInvalidInteger()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                new List<Instruction> { new Instruction(OpCode.ReadInt) },
                new StringReader("abc" + Environment.NewLine),
                new StringWriter()));
    }

    [Fact]
    public void NegShouldThrowOnEmptyStack()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                new List<Instruction> { new Instruction(OpCode.Neg) },
                new StringReader(string.Empty),
                new StringWriter()));
    }

    [Fact]
    public void ArithmeticOverflowShouldThrowVmException()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        List<Instruction> program = new List<Instruction>
        {
            new Instruction(OpCode.Push, int.MaxValue),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Add),
        };

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                program,
                new StringReader(string.Empty),
                new StringWriter()));
    }

    [Fact]
    public void NegatingMinValueShouldThrowVmException()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        List<Instruction> program = new List<Instruction>
        {
            new Instruction(OpCode.Push, int.MinValue),
            new Instruction(OpCode.Neg),
        };

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(
                program,
                new StringReader(string.Empty),
                new StringWriter()));
    }

    private static string ExecuteAndGetOutput(
        IReadOnlyList<Instruction> program,
        string input = "")
    {
        VirtualMachine virtualMachine = new VirtualMachine();
        StringWriter output = new StringWriter();

        virtualMachine.Execute(
            program,
            new StringReader(input),
            output);

        return output.ToString();
    }
}