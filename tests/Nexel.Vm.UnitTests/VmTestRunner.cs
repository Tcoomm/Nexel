namespace Nexel.Vm.UnitTests;

internal static class VmTestRunner
{
    public static VmProgram CreateProgram(
        IReadOnlyList<Instruction> instructions,
        int localCount = 0,
        int globalCount = 0,
        IReadOnlyList<double>? doubleConstants = null,
        params VmFunction[] functions)
    {
        VmFunction entry = new VmFunction("<entry>", 0, 0, localCount, false);
        return new VmProgram(
            instructions,
            new[] { entry }.Concat(functions).ToArray(),
            globalCount,
            0,
            doubleConstants);
    }

    public static string Run(IReadOnlyList<Instruction> instructions, string input = "", IFormatProvider? formatProvider = null) =>
        RunCore((reader, writer) => new VirtualMachine().Execute(instructions, reader, writer), input, formatProvider);

    public static string Run(VmProgram program, string input = "") =>
        RunCore((reader, writer) => new VirtualMachine().Execute(program, reader, writer), input, null)
            .Replace("\r\n", "\n", StringComparison.Ordinal);

    private static string RunCore(Action<TextReader, TextWriter> execute, string input, IFormatProvider? formatProvider)
    {
        using StringReader reader = new StringReader(input);
        using StringWriter writer = new StringWriter(formatProvider);

        execute(reader, writer);

        return writer.ToString();
    }
}