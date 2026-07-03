namespace CSharpDataStructuresAlgorithms.Tests;

internal sealed class TestRunner
{
    private int _passed;
    private int _failed;

    public void Run(string name, Action test)
    {
        try
        {
            test();
            _passed++;
            Console.WriteLine($"PASS {name}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"FAIL {name}: {ex.GetType().Name}: {ex.Message}");
        }
    }

    public int Finish()
    {
        Console.WriteLine();
        Console.WriteLine($"Test result: {_passed} passed, {_failed} failed, {_passed + _failed} total.");
        return _failed == 0 ? 0 : 1;
    }
}

internal sealed class TestFailureException(string message) : Exception(message);

internal static class Check
{
    public static void True(bool condition, string? message = null)
    {
        if (!condition)
        {
            throw new TestFailureException(message ?? "Expected condition to be true.");
        }
    }

    public static void False(bool condition, string? message = null) => True(!condition, message ?? "Expected condition to be false.");

    public static void Equal<T>(T expected, T actual, string? message = null)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new TestFailureException(message ?? $"Expected '{expected}', got '{actual}'.");
        }
    }

    public static void Sequence<T>(IEnumerable<T> expected, IEnumerable<T> actual, string? message = null)
    {
        T[] expectedArray = expected.ToArray();
        T[] actualArray = actual.ToArray();

        if (expectedArray.Length != actualArray.Length)
        {
            throw new TestFailureException(message ?? $"Expected length {expectedArray.Length}, got {actualArray.Length}.");
        }

        for (int i = 0; i < expectedArray.Length; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(expectedArray[i], actualArray[i]))
            {
                throw new TestFailureException(message ?? $"Sequences differ at index {i}: expected '{expectedArray[i]}', got '{actualArray[i]}'.");
            }
        }
    }

    public static TException Throws<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException ex)
        {
            return ex;
        }
        catch (Exception ex)
        {
            throw new TestFailureException($"Expected {typeof(TException).Name}, got {ex.GetType().Name}.");
        }

        throw new TestFailureException($"Expected {typeof(TException).Name}, but no exception was thrown.");
    }
}
