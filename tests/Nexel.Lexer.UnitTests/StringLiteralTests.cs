namespace Nexel.Lexer.UnitTests;

using Nexel.Lexer;

public sealed class StringLiteralTests
{
    public static TheoryData<string, string> ValidStringData =>
        new TheoryData<string, string>
        {
            { "\"\"", string.Empty },
            { "\"Hello\"", "Hello" },
            { "\"Hello world\"", "Hello world" },
            { "\"Hello\\nWorld\"", "Hello\\nWorld" },
            { "\"Column1\\tColumn2\"", "Column1\\tColumn2" },
            { "\"\\\"Nexel\\\"\"", "\\\"Nexel\\\"" },
            { "\"C:\\\\Temp\\\\file.txt\"", "C:\\\\Temp\\\\file.txt" },
            { "\"row\\rnext\"", "row\\rnext" },
            { "\"slash\\\\value\"", "slash\\\\value" },
        };

    [Theory]
    [MemberData(nameof(ValidStringData))]
    public void TokenizeValidStringReturnsStringLiteral(string input, string expectedLexeme)
    {
        Lexer lexer = new Lexer(input);

        IReadOnlyList<Token> tokens = lexer.Tokenize();

        Assert.Equal(2, tokens.Count);
        Assert.Equal(TokenKind.StringLiteral, tokens[0].Kind);
        Assert.Equal(expectedLexeme, tokens[0].Lexeme);
    }
}