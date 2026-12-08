namespace Nexel.TestSupport;

using Nexel.Ast;
using Nexel.Lexer;

internal static class ParserTestSupport
{
    public static ProgramNode Parse(string source)
    {
        IReadOnlyList<Token> tokens = new Lexer(source).Tokenize();
        return new global::Nexel.Parser.Parser(tokens).ParseProgram();
    }
}