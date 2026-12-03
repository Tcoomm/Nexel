namespace Nexel.Ast;

public sealed record BuiltinFunction(
    BuiltinFunctionId Id,
    string Name,
    LangType ReturnType,
    IReadOnlyList<LangType> ParameterTypes);