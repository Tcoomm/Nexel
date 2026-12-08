namespace Nexel.AcceptanceTests;

using Nexel.Execution;
using Nexel.Semantics;

public sealed class NewFeaturesTests
{
    private const string RectangleAreaProgram = """
        int area(int width, int height) {
            return abs(width) * abs(height);
        }

        void main() {
            int width = readInt();
            int height = readInt();
            print(area(width, height));
        }
        """;

    private const string OrderCostProgram = """
        int delivery = 150;

        int total(int price, int count) {
            int subtotal = price * count;
            int discount = min(subtotal / 10, 300);
            return max(subtotal - discount, 0) + delivery;
        }

        void showTotal(int price, int count) {
            print(total(price, count));
            return;
        }

        void main() {
            int price = readInt();
            int count = readInt();
            showTotal(price, count);
        }
        """;

    public static TheoryData<string, string, string> Programs =>
        new TheoryData<string, string, string>
        {
            {
                """
                void main() {
                    int value = 1;
                    print(value);
                    value = 2;
                    print(value);
                }
                """,
                "",
                "1\n2\n"
            },
            {
                """
                void main() {
                    int value = 1;
                    {
                        int value = 2;
                        print(value);
                    }
                    print(value);
                }
                """,
                "",
                "2\n1\n"
            },
            {
                """
                int value = 1;

                int getValue() {
                    return value;
                }

                void main() {
                    int value = 9;
                    print(getValue());
                }
                """,
                "",
                "1\n"
            },
            {
                """
                int increment(int value) {
                    value = value + 1;
                    return value;
                }

                void main() {
                    int original = 5;
                    print(increment(original));
                    print(original);
                }
                """,
                "",
                "6\n5\n"
            },
            {
                """
                int combine(int first, int second) {
                    return first * 100 + second;
                }

                void main() {
                    print(combine(3, 7));
                }
                """,
                "",
                "307\n"
            },
            {
                """
                int test(int value) {
                    {
                        int value = 2;
                        print(value);
                    }
                    return value;
                }

                void main() {
                    print(test(1));
                }
                """,
                "",
                "2\n1\n"
            },
            {
                """
                int counter = 40 + 2;

                int increment() {
                    counter = counter + 1;
                    return counter;
                }

                void main() {
                    print(counter);
                    print(increment());
                    print(counter);
                }
                """,
                "",
                "42\n43\n43\n"
            },
            {
                """
                int value = 1;

                void main() {
                    {
                        int value = 2;
                        print(value);
                    }
                    print(value);
                }
                """,
                "",
                "2\n1\n"
            },
            {
                """
                void main() {
                    print(add(2, 3));
                }

                int add(int left, int right) {
                    return left + right;
                }
                """,
                "",
                "5\n"
            },
            {
                """
                int answer() {
                    return 42;
                }

                int add(int left, int right) {
                    return left + right;
                }

                int twice(int value) {
                    return add(value, value);
                }

                void main() {
                    print(answer());
                    print(twice(add(2, 3)));
                }
                """,
                "",
                "42\n10\n"
            },
            {
                """
                void notify() {
                    print(7);
                }

                void main() {
                    notify();
                    return;
                }
                """,
                "",
                "7\n"
            },
            {
                """
                int getValue() {
                    {
                        return 7;
                    }
                }

                void main() {
                    print(getValue());
                }
                """,
                "",
                "7\n"
            },
            {
                """
                int doubleValue(int value) {
                    return value * 2;
                }

                void main() {
                    print(100 + doubleValue(2));
                }
                """,
                "",
                "104\n"
            },
            {
                """
                int mark(int value) {
                    print(value);
                    return value;
                }

                int pair(int first, int second) {
                    return first * 10 + second;
                }

                void main() {
                    print(pair(mark(1), mark(2)));
                }
                """,
                "",
                "1\n2\n12\n"
            },
            {
                """
                int difference(int left, int right) {
                    return left - right;
                }

                void main() {
                    print(difference(readInt(), readInt()));
                }
                """,
                "10\n3\n",
                "7\n"
            },
            {
                """
                void main() {
                    print(min(3, 7));
                    print(max(3, 7));
                    print(min(4, 4));
                    print(max(4, 4));
                }
                """,
                "",
                "3\n7\n4\n4\n"
            },
            {
                """
                void main() {
                    int x = 5;
                    {
                        int x = x + 1;
                        print(x);
                    }
                    print(x);
                }
                """,
                "",
                "6\n5\n"
            },
            {
                RectangleAreaProgram,
                "-4\n5\n",
                "20\n"
            },
            {
                OrderCostProgram,
                "200\n3\n",
                "690\n"
            },
            { "void main() { print(abs(5)); }", "", "5\n" },
            { "void main() { print(abs(-5)); }", "", "5\n" },
            { "void main() { print(abs(0)); }", "", "0\n" },
        };

    public static TheoryData<string> InvalidPrograms =>
        new TheoryData<string>
        {
            { "int invalid(int value, int value) { return value; } void main() { }" },
            { "int invalid(int value) { int value = 2; return value; } void main() { }" },
            { "int invalid() { print(1); } void main() { }" },
            { "int invalid() { return; } void main() { }" },
            { "void invalid() { return 1; } void main() { }" },
            { "void main() { print(readInt(1)); }" },
            { "void main() { print(); }" },
            { "void main() { print(abs(1, 2)); }" },
            { "void main() { print(min(1)); }" },
            { "void main() { print(max(1, 2, 3)); }" },
            { "int add(int left, int right) { return left + right; } void main() { print(add(1)); }" },
            { "void main() { print(unknown); }" },
            { "void main() { print(unknown()); }" },
            { "void main() { int x = x + 1; }" },
            { "void main() { missing = 1; }" },
            { "void main() { int x = 1; x(); }" },
            { "void main() { print(value); int value = 1; }" },
            { "void main() { int value = 1; int value = 2; }" },
            { "int value = 1; int value = 2; void main() { }" },
            { "int item = 1; int item() { return 1; } void main() { }" },
            { "int helper() { return 1; } int helper() { return 2; } void main() { }" },
            { "int abs(int value) { return value; } void main() { }" },
            { "void main() { main(); }" },
            { "void main() { int main = 1; }" },
            { "void main() { int print = 1; }" },
            { "int helper() { return 1; } void main() { int helper = 1; }" },
            { "int helper(int print) { return print; } void main() { }" },
            { "void noValue() { } void main() { print(noValue() + 1); }" },
            { "void noValue() { } int accept(int value) { return value; } void main() { print(accept(noValue())); }" },
            { "void noValue() { } void main() { int value = noValue(); }" },
            { "void main() { print(-print(1)); }" },
            { "void main() { int x = 1; x = print(1); }" },
            { "void noValue() { } int getValue() { return noValue(); } void main() { print(getValue()); }" },
            { "int first = 1; int second = first + 1; void main() { }" },
            { "int value = readInt(); void main() { }" },
            { "int helper() { return 1; }" },
            { "int main() { return 1; }" },
            { "void main(int value) { }" },
            """
            void main() {
                {
                    int value = 1;
                }
                print(value);
            }
            """,
            """
            int readLocal() {
                return localValue;
            }

            void main() {
                int localValue = 9;
                print(readLocal());
            }
            """,
        };

    public static TheoryData<string, string> RuntimeErrors =>
        new TheoryData<string, string>
        {
            {
                """
                void main() {
                    print(abs(-2147483647 - 1));
                }
                """,
                ""
            },
        };

    public static TheoryData<string> NoOutputCases =>
        new TheoryData<string>
        {
            """
            void main() {
                print(1);
            }
            void broken() {
                print(missing);
            }
            """,
            """
            void main() {
                print(1);
                print(missing);
            }
            """,
        };

    [Theory]
    [MemberData(nameof(NoOutputCases))]
    public void SemanticErrorPreventsOutput(string source)
    {
        using StringReader input = new StringReader(string.Empty);
        using StringWriter output = new StringWriter();

        Assert.Throws<SemanticException>(() => new Interpreter().Execute(source, input, output));
        Assert.Equal(string.Empty, output.ToString());
    }
}