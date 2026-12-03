namespace Nexel.Vm.UnitTests;

public sealed class VmProgramExecutionTests
{
    [Fact]
    public void LocalAndGlobalSlotsAreIsolatedAndDoNotCorruptEachOther()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 2, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.Push, 100),
            new Instruction(OpCode.StoreGlobal, 0),
            new Instruction(OpCode.Push, 200),
            new Instruction(OpCode.StoreLocal, 0),
            new Instruction(OpCode.Push, 300),
            new Instruction(OpCode.StoreLocal, 1),
            new Instruction(OpCode.LoadGlobal, 0),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.LoadLocal, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 1, EntryFunctionIndex: 0);
        Assert.Equal("100\n200\n300\n", RunProgram(program));
    }

    [Fact]
    public void Callf103AssignsParametersInOrderAndReturns7()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        VmFunction sub = new VmFunction("sub", EntryPoint: 5, ParameterCount: 2, LocalCount: 2, ReturnsValue: true);

        Instruction[] instructions =
        {
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.Push, 3),
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.LoadLocal, 1),
            new Instruction(OpCode.Sub),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry, sub }, GlobalCount: 0, EntryFunctionIndex: 0);
        Assert.Equal("7\n", RunProgram(program));
    }

    [Fact]
    public void Call100PlusF2PreservesCallerStackBelowStackBase()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        VmFunction dbl = new VmFunction("dbl", EntryPoint: 6, ParameterCount: 1, LocalCount: 1, ReturnsValue: true);

        Instruction[] instructions =
        {
            new Instruction(OpCode.Push, 100),
            new Instruction(OpCode.Push, 2),
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.Push, 2),
            new Instruction(OpCode.Mul),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry, dbl }, GlobalCount: 0, EntryFunctionIndex: 0);
        Assert.Equal("104\n", RunProgram(program));
    }

    [Fact]
    public void TwoSequentialCallsReceiveFreshLocalFrames()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        VmFunction fn = new VmFunction("fn", EntryPoint: 5, ParameterCount: 0, LocalCount: 1, ReturnsValue: true);

        Instruction[] instructions =
        {
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.Push, 5),
            new Instruction(OpCode.Add),
            new Instruction(OpCode.StoreLocal, 0),
            new Instruction(OpCode.LoadLocal, 0),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry, fn }, GlobalCount: 0, EntryFunctionIndex: 0);
        Assert.Equal("5\n5\n", RunProgram(program));
    }

    [Fact]
    public void VoidCallFollowedByPrintNumberLeavesStackClean()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        VmFunction noop = new VmFunction("noop", EntryPoint: 4, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);

        Instruction[] instructions =
        {
            new Instruction(OpCode.Call, 1),
            new Instruction(OpCode.Push, 42),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry, noop }, GlobalCount: 0, EntryFunctionIndex: 0);
        Assert.Equal("42\n", RunProgram(program));
    }

    [Fact]
    public void AbsMinMaxProduceExpectedResults()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.Push, -15),
            new Instruction(OpCode.Abs),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.Push, 25),
            new Instruction(OpCode.Min),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Push, 10),
            new Instruction(OpCode.Push, 25),
            new Instruction(OpCode.Max),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 0, EntryFunctionIndex: 0);

        Assert.Equal("15\n10\n25\n", RunProgram(program));
    }

    [Fact]
    public void AbsMinimumValueThrowsVmException()
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(OpCode.Push, int.MinValue),
            new Instruction(OpCode.Abs),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 0, EntryFunctionIndex: 0);

        Assert.Throws<VmException>(() => RunProgram(program));
    }

    public static TheoryData<OpCode, int> InvalidInstructions()
    {
        return new TheoryData<OpCode, int>
        {
            { OpCode.Call, 99 },
            { OpCode.LoadLocal, 5 },
            { OpCode.Push, 1 },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidInstructions))]
    public void InvalidInstructionThrowsVmException(OpCode opCode, int operand)
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 1, ReturnsValue: false);
        Instruction[] instructions =
        {
            new Instruction(opCode, operand),
            new Instruction(OpCode.Return),
        };

        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 0, EntryFunctionIndex: 0);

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