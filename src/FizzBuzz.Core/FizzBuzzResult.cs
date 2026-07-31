namespace FizzBuzz.Core;

/// <summary>
/// Result returned by <see cref="FizzBuzzDetector.GetOverlappings"/>:
/// the transformed string plus the number of Fizz/Buzz/FizzBuzz coincidences.
/// Per the spec, each occurrence (Fizz, Buzz or FizzBuzz) contributes 1 to
/// the total <see cref="Count"/>.
/// </summary>
public sealed class FizzBuzzResult
{
    public string OutputString { get; }
    public int FizzCount { get; }
    public int BuzzCount { get; }
    public int FizzBuzzCount { get; }

    /// <summary>Total number of coincidences (Fizz=1, Buzz=1, FizzBuzz=1 each).</summary>
    public int Count => FizzCount + BuzzCount + FizzBuzzCount;

    public FizzBuzzResult(string outputString, int fizzCount, int buzzCount, int fizzBuzzCount)
    {
        OutputString = outputString;
        FizzCount = fizzCount;
        BuzzCount = buzzCount;
        FizzBuzzCount = fizzBuzzCount;
    }

    public override string ToString() =>
        $"FizzBuzzResult(count={Count}, fizz={FizzCount}, buzz={BuzzCount}, fizzBuzz={FizzBuzzCount})";
}
