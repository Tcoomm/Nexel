namespace Nexel.Vm.UnitTests;

public sealed class VirtualMachineTests
{
    public static TheoryData<Instruction[], string, string> Programs =>
        new TheoryData<Instruction[], string, string>
        {
            {
                PushPrint(42),
                "",
                "42\n"
            },
            {
                PushPrint(123),
                "",
                "123\n"
            },
            {
                BinaryProgram(OpCode.Add, 10, 2),
                "",
                "12\n"
            },
            {
                BinaryProgram(OpCode.Sub, 10, 3),
                "",
                "7\n"
            },
            {
                BinaryProgram(OpCode.Mul, 10, 5),
                "",
                "50\n"
            },
            {
                BinaryProgram(OpCode.Div, 20, 5),
                "",
                "4\n"
            },
            {
                BinaryProgram(OpCode.Mod, 17, 5),
                "",
                "2\n"
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Neg),
                    new Instruction(OpCode.Print),
                },
                "",
                "-5\n"
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 7),
                    new Instruction(OpCode.Push, 42),
                    new Instruction(OpCode.Pop),
                    new Instruction(OpCode.Print),
                },
                "",
                "7\n"
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.ReadInt),
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Add),
                    new Instruction(OpCode.Print),
                },
                "7\n",
                "8\n"
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 10),
                    new Instruction(OpCode.Push, 2),
                    new Instruction(OpCode.Push, 5),
                    new Instruction(OpCode.Mul),
                    new Instruction(OpCode.Add),
                    new Instruction(OpCode.Print),
                },
                "",
                "20\n"
            },
            {
                Array.Empty<Instruction>(),
                "",
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 10),
                    new Instruction(OpCode.Print),
                    new Instruction(OpCode.Push, 20),
                    new Instruction(OpCode.Print),
                },
                "",
                "10\n20\n"
            },
        };

    public static TheoryData<Instruction[], string> InvalidPrograms =>
        new TheoryData<Instruction[], string>
        {
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 10),
                    new Instruction(OpCode.Add),
                },
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 10),
                    new Instruction(OpCode.Push, 0),
                    new Instruction(OpCode.Div),
                },
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, 10),
                    new Instruction(OpCode.Push, 0),
                    new Instruction(OpCode.Mod),
                },
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.ReadInt),
                },
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.ReadInt),
                },
                "abc\n"
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Neg),
                },
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, int.MaxValue),
                    new Instruction(OpCode.Push, 1),
                    new Instruction(OpCode.Add),
                },
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, int.MinValue),
                    new Instruction(OpCode.Neg),
                },
                ""
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Jump, 999),
                    new Instruction(OpCode.Return),
                },
                ""
            },
        };

    [Theory]
    [MemberData(nameof(Programs), DisableDiscoveryEnumeration = true)]
    public void ExecuteReturnsExpectedOutput(Instruction[] instructions, string input, string expected)
    {
        Assert.Equal(expected.Replace("\n", Environment.NewLine, StringComparison.Ordinal), VmTestRunner.Run(instructions, input));
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms), DisableDiscoveryEnumeration = true)]
    public void ExecuteInvalidProgramThrowsVmException(Instruction[] instructions, string input)
    {
        Assert.Throws<VmException>(() => VmTestRunner.Run(instructions, input));
    }

    private static Instruction[] PushPrint(int value) =>
        new[] { new Instruction(OpCode.Push, value), new Instruction(OpCode.Print) };

    private static Instruction[] BinaryProgram(OpCode opCode, int left, int right) =>
        new[]
        {
            new Instruction(OpCode.Push, left),
            new Instruction(OpCode.Push, right),
            new Instruction(opCode),
            new Instruction(OpCode.Print),
        };
}