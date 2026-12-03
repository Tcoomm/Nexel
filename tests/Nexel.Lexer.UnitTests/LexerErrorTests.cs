namespace Nexel.Lexer.UnitTests;

using Nexel.Lexer;

public sealed class LexerErrorTests
{
    public static TheoryData<string, string> InvalidCharacterData =>
        new TheoryData<string, string>
        {
            { "&", "Unexpected character '&'" },
            { "|", "Unexpected character '|'" },
            { "@", "Unexpected character '@'" },
        };

    [Theory]
    [MemberData(nameof(InvalidCharacterData))]
    public void TokenizeInvalidCharacterThrowsLexerException(string input, string expectedMessage)
    {
        Lexer lexer = new Lexer(input);

        LexerException exception = Assert.Throws<LexerException>(() => lexer.Tokenize());

        Assert.Contains(expectedMessage, exception.Message, StringComparison.Ordinal);
        Assert.Equal(new SourcePosition(1, 1), exception.Position);
    }

    [Fact]
    public void ConstructorNullSourceThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Lexer(null!));
    }
}