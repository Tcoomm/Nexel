namespace Nexel.Lexer.UnitTests;

using Nexel.Lexer;

public sealed class NegativeLiteralTests
{
    public static TheoryData<string, TokenKind, string> NegativeLiterals =>
        new TheoryData<string, TokenKind, string>
        {
            { "-42", TokenKind.IntegerLiteral, "42" },
            { "-12.5", TokenKind.DoubleLiteral, "12.5" },
        };

    [Theory]
    [MemberData(nameof(NegativeLiterals))]
    public void TokenizeNegativeLiteralReturnsMinusAndNumber(string source, TokenKind kind, string digits)
    {
        IReadOnlyList<Token> tokens = new Lexer(source).Tokenize();

        Assert.Equal(3, tokens.Count);
        Assert.Equal(TokenKind.Minus, tokens[0].Kind);
        Assert.Equal("-", tokens[0].Lexeme);
        Assert.Equal(kind, tokens[1].Kind);
        Assert.Equal(digits, tokens[1].Lexeme);
        Assert.Equal(TokenKind.EndOfFile, tokens[2].Kind);
    }
}