namespace Nexel.Vm.UnitTests;

public sealed class ControlFlowVmTests
{
    public static TheoryData<OpCode, int, string> ConditionalJumpCases =>
        new TheoryData<OpCode, int, string>
        {
            { OpCode.JumpIfFalse, 0, "2\n" },
            { OpCode.JumpIfTrue, 1, "2\n" },
            { OpCode.JumpIfFalse, 1, "1\n2\n" },
            { OpCode.JumpIfTrue, 0, "1\n2\n" },
        };

    [Fact]
    public void JumpSkipsInstructions()
    {
        string output = Run(
            new Instruction(OpCode.Jump, 3),
            new Instruction(OpCode.Push, 99),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Push, 42),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return));

        Assert.Equal("42\n", output);
    }

    [Theory]
    [MemberData(nameof(ConditionalJumpCases))]
    public void ConditionalJumpFollowsCondition(OpCode opCode, int condition, string expected)
    {
        string output = Run(
            new Instruction(OpCode.PushBool, condition),
            new Instruction(opCode, 4),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Push, 2),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return));

        Assert.Equal(expected, output);
    }

    [Fact]
    public void JumpToOutOfBoundsThrowsVmException()
    {
        VirtualMachine virtualMachine = new VirtualMachine();

        List<Instruction> program = new List<Instruction>
        {
            new Instruction(OpCode.Jump, 999),
            new Instruction(OpCode.Return),
        };

        Assert.Throws<VmException>(() =>
            virtualMachine.Execute(program, new StringReader(string.Empty), new StringWriter()));
    }

    [Fact]
    public void PushBoolNormalizesNonZeroToTrue()
    {
        string output = Run(
            new Instruction(OpCode.PushBool, 5),
            new Instruction(OpCode.JumpIfFalse, 5),
            new Instruction(OpCode.Push, 1),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Push, 2),
            new Instruction(OpCode.Print),
            new Instruction(OpCode.Return));

        Assert.Equal("1\n2\n", output);
    }

    private static string Run(params Instruction[] instructions)
    {
        VmFunction entry = new VmFunction("<entry>", EntryPoint: 0, ParameterCount: 0, LocalCount: 0, ReturnsValue: false);
        VmProgram program = new VmProgram(instructions, new[] { entry }, GlobalCount: 0, EntryFunctionIndex: 0);
        using StringReader reader = new StringReader(string.Empty);
        using StringWriter writer = new StringWriter();

        new VirtualMachine().Execute(program, reader, writer);

        return writer.ToString().Replace("\r\n", "\n");
    }
}