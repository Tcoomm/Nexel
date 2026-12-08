namespace Nexel.Parser;

using Nexel.Lexer;

public sealed class ParserException : Exception
{
    public ParserException(string message, SourcePosition position)
        : base($"{message} at {position}")
    {
        Position = position;
    }

    public SourcePosition Position { get; }
}