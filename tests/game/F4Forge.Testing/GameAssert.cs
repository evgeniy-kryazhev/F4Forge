using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace F4Forge.Testing;

/// <summary>Expectations for in-game tests. A failed expectation throws <see cref="GameTestFailedException"/>.</summary>
public sealed class GameAssert
{
    /// <summary>Requires a condition to be true.</summary>
    public void True([DoesNotReturnIf(false)] bool condition, string? message = null,
        [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        if (!condition)
        {
            throw new GameTestFailedException(message ?? $"Expected true: {expression}");
        }
    }

    /// <summary>Requires a condition to be false.</summary>
    public void False([DoesNotReturnIf(true)] bool condition, string? message = null,
        [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        if (condition)
        {
            throw new GameTestFailedException(message ?? $"Expected false: {expression}");
        }
    }

    /// <summary>Requires two values to be equal.</summary>
    public void Equal<T>(T expected, T actual, [CallerArgumentExpression(nameof(actual))] string expression = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new GameTestFailedException($"Expected {expression} to be {Describe(expected)}, but it was {Describe(actual)}.");
        }
    }

    /// <summary>Requires two floating-point values to differ by no more than <paramref name="tolerance"/>.</summary>
    public void Near(float expected, float actual, float tolerance = 0.001f,
        [CallerArgumentExpression(nameof(actual))] string expression = "")
    {
        if (!(MathF.Abs(expected - actual) <= tolerance))
        {
            throw new GameTestFailedException($"Expected {expression} to be {expected} ± {tolerance}, but it was {actual}.");
        }
    }

    /// <summary>Requires a value to be present and returns it.</summary>
    public T NotNull<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string expression = "")
        where T : class
    {
        if (value is null)
        {
            throw new GameTestFailedException($"Expected {expression} to have a value.");
        }
        return value;
    }

    /// <summary>Requires a nullable value to be present and returns it.</summary>
    public T HasValue<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string expression = "")
        where T : struct
    {
        if (value is null)
        {
            throw new GameTestFailedException($"Expected {expression} to have a value.");
        }
        return value.Value;
    }

    /// <summary>Requires a value to be absent.</summary>
    public void Null(object? value, [CallerArgumentExpression(nameof(value))] string expression = "")
    {
        if (value is not null)
        {
            throw new GameTestFailedException($"Expected {expression} to be null, but it was {Describe(value)}.");
        }
    }

    /// <summary>Requires an action to throw <typeparamref name="TException"/> and returns the exception.</summary>
    public TException Throws<TException>(Action action, [CallerArgumentExpression(nameof(action))] string expression = "")
        where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(action);
        try
        {
            action();
        }
        catch (TException exception)
        {
            return exception;
        }
        catch (Exception exception)
        {
            throw new GameTestFailedException(
                $"Expected {expression} to throw {typeof(TException).Name}, but it threw {exception.GetType().Name}: {exception.Message}");
        }
        throw new GameTestFailedException($"Expected {expression} to throw {typeof(TException).Name}.");
    }

    private static string Describe<T>(T value)
    {
        return value switch
        {
            null => "null",
            string text => $"\"{text}\"",
            _ => value.ToString() ?? value.GetType().Name
        };
    }
}
