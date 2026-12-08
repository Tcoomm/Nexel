namespace Nexel.Vm.UnitTests;

public sealed class VmProgramExecutionTests
{
    public static TheoryData<VmProgram, string, string> Programs =>
        new TheoryData<VmProgram, string, string>
        {
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.Jump, 3),
                        new Instruction(OpCode.Push, 99),
                        new Instruction(OpCode.Print),
                        new Instruction(OpCode.Push, 42),
                        new Instruction(OpCode.Print),
                        new Instruction(OpCode.Return),
                    }),
                "",
                "42\n"
            },
            {
                ConditionalJumpProgram(OpCode.JumpIfFalse, 0, 4),
                "",
                "2\n"
            },
            {
                ConditionalJumpProgram(OpCode.JumpIfTrue, 1, 4),
                "",
                "2\n"
            },
            {
                ConditionalJumpProgram(OpCode.JumpIfFalse, 1, 4),
                "",
                "1\n2\n"
            },
            {
                ConditionalJumpProgram(OpCode.JumpIfTrue, 0, 4),
                "",
                "1\n2\n"
            },
            {
                ConditionalJumpProgram(OpCode.JumpIfFalse, 5, 5),
                "",
                "1\n2\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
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
                    },
                    doubleConstants: new[] { 1.25, 2.5 }),
                "",
                "3.75\n1\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.Push, int.MaxValue),
                        new Instruction(OpCode.IntToDouble),
                        new Instruction(OpCode.PrintDouble),
                        new Instruction(OpCode.PushDouble, 0),
                        new Instruction(OpCode.DoubleToInt),
                        new Instruction(OpCode.Print),
                        new Instruction(OpCode.Return),
                    },
                    doubleConstants: new[] { -3.9 }),
                "",
                "2147483647\n-3\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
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
                    },
                    localCount: 2,
                    globalCount: 1),
                "",
                "100\n200\n300\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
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
                    },
                    functions: new[] { new VmFunction("sub", 5, 2, 2, true) }),
                "",
                "7\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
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
                    },
                    functions: new[] { new VmFunction("dbl", 6, 1, 1, true) }),
                "",
                "104\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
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
                    },
                    functions: new[] { new VmFunction("fn", 5, 0, 1, true) }),
                "",
                "5\n5\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.Call, 1),
                        new Instruction(OpCode.Push, 42),
                        new Instruction(OpCode.Print),
                        new Instruction(OpCode.Return),
                        new Instruction(OpCode.Return),
                    },
                    functions: new[] { new VmFunction("noop", 4, 0, 0, false) }),
                "",
                "42\n"
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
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
                    }),
                "",
                "15\n10\n25\n"
            },
        };

    public static TheoryData<VmProgram, string> InvalidPrograms =>
        new TheoryData<VmProgram, string>
        {
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.Push, int.MinValue),
                        new Instruction(OpCode.Abs),
                        new Instruction(OpCode.Return),
                    }),
                ""
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.Call, 99),
                        new Instruction(OpCode.Return),
                    },
                    localCount: 1),
                ""
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.LoadLocal, 5),
                        new Instruction(OpCode.Return),
                    },
                    localCount: 1),
                ""
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.Push, 1),
                        new Instruction(OpCode.Return),
                    },
                    localCount: 1),
                ""
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.PushDouble, 0),
                        new Instruction(OpCode.Return),
                    }),
                ""
            },
            {
                VmTestRunner.CreateProgram(
                    new Instruction[]
                    {
                        new Instruction(OpCode.Push, 1),
                        new Instruction(OpCode.PushDouble, 0),
                        new Instruction(OpCode.Add),
                        new Instruction(OpCode.Return),
                    },
                    doubleConstants: new[] { 1.5 }),
                ""
            },
            {
                ReadDoubleProgram(),
                "abc\n"
            },
            {
                ReadDoubleProgram(),
                "NaN\n"
            },
            {
                ReadDoubleProgram(),
                "Infinity\n"
            },
            {
                ReadDoubleProgram(),
                "-Infinity\n"
            },
            {
                ReadDoubleProgram(),
                "1,5\n"
            },
            {
                ReadDoubleProgram(),
                "1,000.5\n"
            },
            {
                DoubleToIntProgram(2147483648.0),
                ""
            },
            {
                DoubleToIntProgram(-2147483649.0),
                ""
            },
            {
                DoubleToIntProgram(double.NaN),
                ""
            },
            {
                DoubleToIntProgram(double.PositiveInfinity),
                ""
            },
            {
                DoubleToIntProgram(double.NegativeInfinity),
                ""
            },
        };

    [Theory]
    [MemberData(nameof(Programs), DisableDiscoveryEnumeration = true)]
    public void ExecuteReturnsExpectedOutput(VmProgram program, string input, string expected)
    {
        Assert.Equal(expected, VmTestRunner.Run(program, input));
    }

    [Theory]
    [MemberData(nameof(InvalidPrograms), DisableDiscoveryEnumeration = true)]
    public void ExecuteInvalidProgramThrowsVmException(VmProgram program, string input)
    {
        Assert.Throws<VmException>(() => VmTestRunner.Run(program, input));
    }

    private static VmProgram ConditionalJumpProgram(OpCode opCode, int condition, int target) =>
        VmTestRunner.CreateProgram(
            new[]
            {
                new Instruction(OpCode.PushBool, condition),
                new Instruction(opCode, target),
                new Instruction(OpCode.Push, 1),
                new Instruction(OpCode.Print),
                new Instruction(OpCode.Push, 2),
                new Instruction(OpCode.Print),
                new Instruction(OpCode.Return),
            });

    private static VmProgram ReadDoubleProgram() =>
        VmTestRunner.CreateProgram(new[] { new Instruction(OpCode.ReadDouble), new Instruction(OpCode.Return) });

    private static VmProgram DoubleToIntProgram(double value) =>
        VmTestRunner.CreateProgram(
            new[]
            {
                new Instruction(OpCode.PushDouble, 0),
                new Instruction(OpCode.DoubleToInt),
                new Instruction(OpCode.Return),
            },
            doubleConstants: new[] { value });
}