namespace Nexel.Semantics;

using Nexel.Ast;

internal sealed class DeclarationPass : AbstractPass
{
    private readonly Dictionary<string, VariableSymbol> _globals = new Dictionary<string, VariableSymbol>(StringComparer.Ordinal);
    private readonly Dictionary<string, FunctionSymbol> _functions = LanguageFacts.Builtins.Values
        .ToDictionary(
            builtin => builtin.Name,
            builtin => new FunctionSymbol(builtin.Name, builtin.ReturnType, builtin.ParameterTypes),
            StringComparer.Ordinal);

    public IReadOnlyDictionary<string, VariableSymbol> Globals => _globals;

    public IReadOnlyDictionary<string, FunctionSymbol> Functions => _functions;

    public override void Visit(ProgramNode node)
    {
        base.Visit(node);

        if (!_functions.TryGetValue(LanguageFacts.EntryPointName, out FunctionSymbol? main))
        {
            throw new SemanticException($"Program must define 'void {LanguageFacts.EntryPointName}()'", node.Position);
        }

        node.MainFunction = main;
    }

    public override void Visit(VariableDeclaration node)
    {
        EnsureNameAvailable(node.Name, node.Position);

        if (node.Type != LangType.Int && node.Type != LangType.Bool && node.Type != LangType.Double)
        {
            throw new SemanticException("Global variable must have type int, bool, or double", node.Position);
        }

        VariableSymbol symbol = new VariableSymbol(node.Name, node.Type);
        _globals.Add(symbol.Name, symbol);
        node.Symbol = symbol;
    }

    public override void Visit(FunctionDeclaration node)
    {
        EnsureNameAvailable(node.Name, node.Position);

        if (node.ReturnType != LangType.Int
            && node.ReturnType != LangType.Bool
            && node.ReturnType != LangType.Double
            && node.ReturnType != LangType.Void)
        {
            throw new SemanticException("Invalid function return type", node.Position);
        }

        if (node.Name == LanguageFacts.EntryPointName && (node.ReturnType != LangType.Void || node.Parameters.Count != 0))
        {
            throw new SemanticException($"Function '{LanguageFacts.EntryPointName}' must have signature 'void {LanguageFacts.EntryPointName}()'", node.Position);
        }

        FunctionSymbol symbol = new FunctionSymbol(node.Name, node.ReturnType, node.Parameters.Select(parameter => parameter.Type).ToArray());
        _functions.Add(symbol.Name, symbol);
        node.Symbol = symbol;
    }

    private void EnsureNameAvailable(string name, AstPosition position)
    {
        if (_globals.ContainsKey(name) || _functions.ContainsKey(name))
        {
            throw new SemanticException($"Duplicate or conflicting top-level declaration '{name}'", position);
        }
    }
}