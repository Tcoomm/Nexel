namespace Nexel.Lexer.UnitTests;

using Nexel.Lexer;

public sealed class LexerErrorTests
{
    public static TheoryData<string, string, int> InvalidSourceData =>
        new TheoryData<string, string, int>
        {
            { "&", "Unexpected character '&'", 1 },
            { "|", "Unexpected character '|'", 1 },
            { "@", "Unexpected character '@'", 1 },
            { "/* comment", "Unterminated multi-line comment", 1 },
            { "\"Hello", "Unterminated string literal", 1 },
            { "\"Hello\nWorld\"", "Unterminated string literal", 1 },
            { "\"Hello\rWorld\"", "Unterminated string literal", 1 },
            { "\"ends-with-backslash\\", "Unterminated string literal", 1 },
            { "\"ab\\q\"", "Unknown escape sequence", 4 },
        };

    [Theory]
    [MemberData(nameof(InvalidSourceData))]
    public void TokenizeInvalidSourceThrowsLexerException(string source, string expectedMessage, int column)
    {
        Lexer lexer = new Lexer(source);
        LexerException exception = Assert.Throws<LexerException>(() => lexer.Tokenize());

        Assert.Contains(expectedMessage, exception.Message, StringComparison.Ordinal);
        Assert.Equal(new SourcePosition(1, column), exception.Position);
    }

    [Fact]
    public void ConstructorNullSourceThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Lexer(null!));
    }
}