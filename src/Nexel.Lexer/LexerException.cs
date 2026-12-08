namespace Nexel.Lexer;

public sealed class LexerException : Exception
{
    public LexerException(string message, SourcePosition position)
        : base($"{message} at {position}")
    {
        Position = position;
    }

    public SourcePosition Position { get; }
}