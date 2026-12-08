namespace Nexel.Lexer.UnitTests;

using Nexel.Lexer;

public sealed class OperatorTests
{
    [Fact]
    public void TokenizeAdjacentLongAndShortOperatorsUsesLongestMatch()
    {
        Lexer lexer = new Lexer("= == < <= > >= ! !=");

        IReadOnlyList<Token> tokens = lexer.Tokenize();

        TokenKind[] expectedKinds =
        {
            TokenKind.Assign,
            TokenKind.Equal,
            TokenKind.Less,
            TokenKind.LessOrEqual,
            TokenKind.Greater,
            TokenKind.GreaterOrEqual,
            TokenKind.Not,
            TokenKind.NotEqual,
            TokenKind.EndOfFile,
        };

        Assert.Equal(expectedKinds, tokens.Select(token => token.Kind));
    }
}