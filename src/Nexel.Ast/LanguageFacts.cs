namespace Nexel.Ast;

using System.Collections.Frozen;

public static class LanguageFacts
{
    public const string EntryPointName = "main";

    public static IReadOnlyDictionary<string, BuiltinFunction> Builtins { get; } = new[]
    {
        new BuiltinFunction(BuiltinFunctionId.ReadInt, "readInt", LangType.Int, Array.Empty<LangType>()),
        new BuiltinFunction(BuiltinFunctionId.Print, "print", LangType.Void, new[] { LangType.Int }),
        new BuiltinFunction(BuiltinFunctionId.ReadDouble, "readDouble", LangType.Double, Array.Empty<LangType>()),
        new BuiltinFunction(BuiltinFunctionId.PrintDouble, "printDouble", LangType.Void, new[] { LangType.Double }),
        new BuiltinFunction(BuiltinFunctionId.ToDouble, "toDouble", LangType.Double, new[] { LangType.Int }),
        new BuiltinFunction(BuiltinFunctionId.ToInt, "toInt", LangType.Int, new[] { LangType.Double }),
        new BuiltinFunction(BuiltinFunctionId.Abs, "abs", LangType.Int, new[] { LangType.Int }),
        new BuiltinFunction(BuiltinFunctionId.Min, "min", LangType.Int, new[] { LangType.Int, LangType.Int }),
        new BuiltinFunction(BuiltinFunctionId.Max, "max", LangType.Int, new[] { LangType.Int, LangType.Int }),
    }.ToFrozenDictionary(builtin => builtin.Name, StringComparer.Ordinal);

    public static bool IsValueType(LangType type) => type is LangType.Int or LangType.Bool or LangType.Double;
}