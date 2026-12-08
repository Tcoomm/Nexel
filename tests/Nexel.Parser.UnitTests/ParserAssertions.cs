namespace Nexel.Parser.UnitTests;

using Nexel.Ast;
using Nexel.TestSupport;

internal static class ParserAssertions
{
    public static FunctionDeclaration ParseMain(string body)
    {
        ProgramNode program = ParserTestSupport.Parse("void main() { " + body + " }");
        return Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
    }

    public static Expression PrintArgument(string body)
    {
        FunctionDeclaration main = ParseMain(body);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));
        CallExpression print = Assert.IsType<CallExpression>(statement.Expression);

        Assert.Equal("print", print.Name);
        return Assert.Single(print.Arguments);
    }
}