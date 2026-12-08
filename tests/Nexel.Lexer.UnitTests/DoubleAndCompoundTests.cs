namespace Nexel.Lexer.UnitTests;

using Nexel.Lexer;

public sealed class DoubleAndCompoundTests
{
    [Fact]
    public void TokenizeDotWithoutDigitsOnBothSidesDoesNotProduceDoubleLiteral()
    {
        IReadOnlyList<Token> trailingDot = new Lexer("1.").Tokenize();
        Assert.Equal(
            new[] { TokenKind.IntegerLiteral, TokenKind.Dot, TokenKind.EndOfFile },
            trailingDot.Select(token => token.Kind));

        IReadOnlyList<Token> leadingDot = new Lexer(".5").Tokenize();
        Assert.Equal(
            new[] { TokenKind.Dot, TokenKind.IntegerLiteral, TokenKind.EndOfFile },
            leadingDot.Select(token => token.Kind));
    }

    [Fact]
    public void TokenizeSlashAssignAndCommentsTracksPositionsAccurately()
    {
        string source = "/* comment */\ndouble x = 1.5;\nx /= 2.0; // end\nx = x / 1.0;";
        IReadOnlyList<Token> tokens = new Lexer(source).Tokenize();

        Assert.Equal(TokenKind.Double, tokens[0].Kind);
        Assert.Equal(new SourcePosition(2, 1), tokens[0].Position);
        Assert.Equal(TokenKind.DoubleLiteral, tokens[3].Kind);
        Assert.Equal(new SourcePosition(2, 12), tokens[3].Position);
        Assert.Equal(TokenKind.SlashAssign, tokens[6].Kind);
        Assert.Equal(new SourcePosition(3, 3), tokens[6].Position);
        Assert.Equal(TokenKind.Slash, tokens[12].Kind);
        Assert.Equal(new SourcePosition(4, 7), tokens[12].Position);
    }
}