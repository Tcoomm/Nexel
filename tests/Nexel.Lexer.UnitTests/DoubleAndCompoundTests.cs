using Nexel.Lexer;

namespace Nexel.Lexer.UnitTests;

public sealed class DoubleAndCompoundTests
{
    public static TheoryData<string> ValidDoubleLiterals =>
        new TheoryData<string>
        {
            "0.0",
            "0.25",
            "12.5",
            "100.001",
        };

    public static TheoryData<string, TokenKind> CompoundOperators =>
        new TheoryData<string, TokenKind>
        {
            { "+=", TokenKind.PlusAssign },
            { "-=", TokenKind.MinusAssign },
            { "*=", TokenKind.StarAssign },
            { "/=", TokenKind.SlashAssign },
            { "double", TokenKind.Double },
        };

    [Theory]
    [MemberData(nameof(ValidDoubleLiterals))]
    public void Tokenize_ValidDoubleLiteral_ReturnsDoubleLiteral(string input)
    {
        Lexer lexer = new Lexer(input);

        IReadOnlyList<Token> tokens = lexer.Tokenize();

        Assert.Equal(2, tokens.Count);
        Assert.Equal(TokenKind.DoubleLiteral, tokens[0].Kind);
        Assert.Equal(input, tokens[0].Lexeme);
        Assert.Equal(TokenKind.EndOfFile, tokens[1].Kind);
    }

    [Fact]
    public void Tokenize_DotWithoutDigitsOnBothSides_DoesNotProduceDoubleLiteral()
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
    public void Tokenize_NegativeDouble_ReturnsMinusAndDoubleLiteral()
    {
        IReadOnlyList<Token> tokens = new Lexer("-12.5").Tokenize();

        Assert.Equal(3, tokens.Count);
        Assert.Equal(TokenKind.Minus, tokens[0].Kind);
        Assert.Equal(TokenKind.DoubleLiteral, tokens[1].Kind);
        Assert.Equal("12.5", tokens[1].Lexeme);
    }

    [Theory]
    [MemberData(nameof(CompoundOperators))]
    public void Tokenize_DoubleKeywordAndCompoundOperators_ReturnsExpectedKind(string input, TokenKind expected)
    {
        IReadOnlyList<Token> tokens = new Lexer(input).Tokenize();

        Assert.Equal(2, tokens.Count);
        Assert.Equal(expected, tokens[0].Kind);
        Assert.Equal(input, tokens[0].Lexeme);
    }

    [Fact]
    public void Tokenize_SlashAssignAndComments_TracksPositionsAccurately()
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