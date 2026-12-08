namespace Nexel.AcceptanceTests;

public static class ControlFlowTests
{
    private const string FactorialSource = """
        int factorial(int n) {
            if (n <= 1) {
                return 1;
            } else {
                return n * factorial(n - 1);
            }
        }

        void main() {
            print(factorial(readInt()));
        }
        """;

    private const string IsPrimeSource = """
        bool isPrime(int n) {
            if (n < 2) {
                return false;
            }
            for (int i = 2; i <= n / i; i = i + 1) {
                if (n % i == 0) {
                    return false;
                }
            }
            return true;
        }

        void main() {
            if (isPrime(readInt())) {
                print(1);
            } else {
                print(0);
            }
        }
        """;

    private const string WhileLoopSource = """
        void main() {
            int sum = 0;
            int n = 5;
            while (n > 0) {
                sum = sum + n;
                n = n - 1;
            }
            print(sum);
        }
        """;

    private const string MutualRecursionSource = """
        bool even(int n) {
            if (n == 0) {
                return true;
            }
            return odd(n - 1);
        }

        bool odd(int n) {
            if (n == 0) {
                return false;
            }
            return even(n - 1);
        }

        void main() {
            if (even(readInt())) {
                print(1);
            } else {
                print(0);
            }
        }
        """;

    private const string ShortCircuitSkipSource = """
        void main() {
            bool first = false && (readInt() > 0);
            bool second = true || (readInt() > 0);
            if (!first && second) {
                print(1);
            }
        }
        """;

    private const string ShortCircuitEvaluateSource = """
        void main() {
            bool first = true && (readInt() > 0);
            bool second = false || (readInt() > 0);
            if (first && second) {
                print(1);
            } else {
                print(0);
            }
        }
        """;

    private const string VoidFunctionIfFalseSource = """
        void main() {
            if (false) {
                return;
            }
            print(1);
        }
        """;

    private const string VoidFunctionIfElseBothReturnSource = """
        void f(int x) {
            if (x > 0) {
                return;
            } else {
                return;
            }
        }

        void main() {
            f(1);
            print(1);
        }
        """;

    public static TheoryData<string, string, string> Programs =>
        new TheoryData<string, string, string>
        {
            {
                WhileLoopSource,
                "",
                "15\n"
            },
            {
                ShortCircuitSkipSource,
                "",
                "1\n"
            },
            {
                VoidFunctionIfFalseSource,
                "",
                "1\n"
            },
            {
                VoidFunctionIfElseBothReturnSource,
                "",
                "1\n"
            },
            {
                """
                void f() {
                    if (false) {
                        return;
                    }
                }

                void g() {
                    print(99);
                }

                void main() {
                    f();
                    print(1);
                }
                """,
                "",
                "1\n"
            },
            {
                """
                void main() {
                    if (false) {
                        return;
                    }
                }
                """,
                "",
                ""
            },
            { FactorialSource, "0\n", "1\n" },
            { FactorialSource, "5\n", "120\n" },
            { IsPrimeSource, "1\n", "0\n" },
            { IsPrimeSource, "2\n", "1\n" },
            { IsPrimeSource, "9\n", "0\n" },
            { IsPrimeSource, "17\n", "1\n" },
            { MutualRecursionSource, "4\n", "1\n" },
            { MutualRecursionSource, "5\n", "0\n" },
            { ShortCircuitEvaluateSource, "1\n2\n", "1\n" },
            { ShortCircuitEvaluateSource, "1\n-1\n", "0\n" },
            { ShortCircuitEvaluateSource, "-1\n2\n", "0\n" },
        };
}