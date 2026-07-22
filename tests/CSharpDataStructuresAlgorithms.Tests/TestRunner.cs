namespace CSharpDataStructuresAlgorithms.Tests;

internal sealed class TestRunner
{
    public void Run(string name, Action test)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(test);
        test();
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
