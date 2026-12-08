namespace Nexel.Lexer.UnitTests;

using Nexel.Lexer;

public sealed class SingleTokenTests
{
    public static TheoryData<string, TokenKind> Cases =>
        new TheoryData<string, TokenKind>
        {
            { "int", TokenKind.Int },
            { "string", TokenKind.String },
            { "bool", TokenKind.Bool },
            { "void", TokenKind.Void },
            { "if", TokenKind.If },
            { "else", TokenKind.Else },
            { "while", TokenKind.While },
            { "return", TokenKind.Return },
            { "struct", TokenKind.Struct },
            { "true", TokenKind.True },
            { "false", TokenKind.False },
            { "+", TokenKind.Plus },
            { "-", TokenKind.Minus },
            { "*", TokenKind.Star },
            { "/", TokenKind.Slash },
            { "%", TokenKind.Percent },
            { "=", TokenKind.Assign },
            { "==", TokenKind.Equal },
            { "!=", TokenKind.NotEqual },
            { "<", TokenKind.Less },
            { "<=", TokenKind.LessOrEqual },
            { ">", TokenKind.Greater },
            { ">=", TokenKind.GreaterOrEqual },
            { "&&", TokenKind.And },
            { "||", TokenKind.Or },
            { "!", TokenKind.Not },
            { "(", TokenKind.LeftParen },
            { ")", TokenKind.RightParen },
            { "{", TokenKind.LeftBrace },
            { "}", TokenKind.RightBrace },
            { "[", TokenKind.LeftBracket },
            { "]", TokenKind.RightBracket },
            { ";", TokenKind.Semicolon },
            { ",", TokenKind.Comma },
            { ".", TokenKind.Dot },
            { "x", TokenKind.Identifier },
            { "value", TokenKind.Identifier },
            { "Value", TokenKind.Identifier },
            { "_value", TokenKind.Identifier },
            { "value2", TokenKind.Identifier },
            { "some_long_name", TokenKind.Identifier },
            { "While", TokenKind.Identifier },
            { "whileCount", TokenKind.Identifier },
            { "0", TokenKind.IntegerLiteral },
            { "1", TokenKind.IntegerLiteral },
            { "42", TokenKind.IntegerLiteral },
            { "100", TokenKind.IntegerLiteral },
            { "100500", TokenKind.IntegerLiteral },
            { "0.0", TokenKind.DoubleLiteral },
            { "0.25", TokenKind.DoubleLiteral },
            { "12.5", TokenKind.DoubleLiteral },
            { "100.001", TokenKind.DoubleLiteral },
            { "+=", TokenKind.PlusAssign },
            { "-=", TokenKind.MinusAssign },
            { "*=", TokenKind.StarAssign },
            { "/=", TokenKind.SlashAssign },
            { "double", TokenKind.Double },
        };

    [Theory]
    [MemberData(nameof(Cases))]
    public void TokenizeSingleTokenReturnsExpectedKindAndLexeme(string source, TokenKind kind)
    {
        IReadOnlyList<Token> tokens = new Lexer(source).Tokenize();

        Assert.Equal(2, tokens.Count);
        Assert.Equal(kind, tokens[0].Kind);
        Assert.Equal(source, tokens[0].Lexeme);
        Assert.Equal(TokenKind.EndOfFile, tokens[1].Kind);
    }
}