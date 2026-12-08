namespace Nexel.Vm.UnitTests;

using System.Globalization;

public sealed class VirtualMachineCultureTests
{
    public static TheoryData<Instruction[], string, string> Programs =>
        new TheoryData<Instruction[], string, string>
        {
            {
                new Instruction[]
                {
                    new Instruction(OpCode.Push, -5),
                    new Instruction(OpCode.Print),
                },
                "",
                "-5\n"
            },
            {
                new Instruction[]
                {
                    new Instruction(OpCode.ReadDouble),
                    new Instruction(OpCode.PrintDouble),
                    new Instruction(OpCode.Return),
                },
                "-2.5\n",
                "-2.5\n"
            },
        };

    [Theory]
    [MemberData(nameof(Programs), DisableDiscoveryEnumeration = true)]
    public void InputAndOutputUseInvariantCulture(Instruction[] instructions, string input, string expected)
    {
        CultureInfo culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NumberDecimalSeparator = ",";
        culture.NumberFormat.NegativeSign = "~";

        Assert.Equal(expected.Replace("\n", Environment.NewLine, StringComparison.Ordinal), VmTestRunner.Run(instructions, input, culture));
    }
}