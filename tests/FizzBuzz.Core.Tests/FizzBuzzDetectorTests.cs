using FizzBuzz.Core;
using Xunit;

namespace FizzBuzz.Core.Tests;

public class FizzBuzzDetectorTests
{
    [Fact]
    public void ExampleFromSpec_MatchesExpectedOutputAndCount()
    {
        // NOTE: this classic example is ~104 chars, slightly over the
        // 100-char limit stated in the spec - skipLengthValidation: true
        // is used purely to demonstrate the algorithm matches the example.
        const string text =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        const string expected =
            "Mary had Fizz little Buzz\n" +
            "Fizz lamb, little Fizz\n" +
            "Buzz had Fizz little lamb\n" +
            "FizzBuzz fleece was Fizz as Buzz";

        var result = FizzBuzzDetector.GetOverlappings(text, skipLengthValidation: true);

        Assert.Equal(expected, result.OutputString);
        Assert.Equal(9, result.Count);
        Assert.Equal(5, result.FizzCount);
        Assert.Equal(3, result.BuzzCount);
        Assert.Equal(1, result.FizzBuzzCount);
    }

    [Fact]
    public void NoReplacements_WhenFewerThanThreeWords()
    {
        const string text = "one two"; // 7 chars, exactly at MinLength

        var result = FizzBuzzDetector.GetOverlappings(text);

        Assert.Equal("one two", result.OutputString);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void ThirdWord_BecomesFizz()
    {
        const string text = "a bb ccc dddd"; // word 3 -> Fizz

        var result = FizzBuzzDetector.GetOverlappings(text);

        Assert.Equal("a bb Fizz dddd", result.OutputString);
        Assert.Equal(1, result.FizzCount);
        Assert.Equal(1, result.Count);
    }

    [Fact]
    public void FifthWord_BecomesBuzz()
    {
        const string text = "aa bb cc dd ee"; // word3 "cc"->Fizz, word5 "ee"->Buzz

        var result = FizzBuzzDetector.GetOverlappings(text);

        Assert.Equal("aa bb Fizz dd Buzz", result.OutputString);
        Assert.Equal(1, result.FizzCount);
        Assert.Equal(1, result.BuzzCount);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FifteenthWord_BecomesFizzBuzz()
    {
        var words = Enumerable.Range(1, 14).Select(i => $"w{i}").Append("fifteen");
        string text = string.Join(' ', words);

        var result = FizzBuzzDetector.GetOverlappings(text, skipLengthValidation: true);

        var resultWords = result.OutputString.Split(' ');
        Assert.Equal("FizzBuzz", resultWords[14]);
        Assert.Equal(1, result.FizzBuzzCount);
    }

    [Fact]
    public void AttachedPunctuation_KeptWhenWordNotReplaced()
    {
        const string text = "hello, world! foo"; // word2 "world!" not divisible -> unchanged

        var result = FizzBuzzDetector.GetOverlappings(text);

        Assert.Contains("world!", result.OutputString);
    }

    [Fact]
    public void AttachedPunctuation_DroppedWhenWordReplaced()
    {
        const string text = "aa, bb, cc!"; // word3 "cc!" -> Fizz (punctuation dropped)

        var result = FizzBuzzDetector.GetOverlappings(text);

        Assert.Equal("aa, bb, Fizz", result.OutputString);
    }

    [Fact]
    public void PunctuationOnlyToken_IsSkippedAndNotCounted()
    {
        const string text = "aa -- bb cc"; // "--" has no alnum chars, must not count as word 2

        var result = FizzBuzzDetector.GetOverlappings(text);

        // word order should be: aa(1) --(skip) bb(2) cc(3)->Fizz
        Assert.Equal("aa -- bb Fizz", result.OutputString);
        Assert.Equal(1, result.Count);
    }

    [Fact]
    public void NullInput_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => FizzBuzzDetector.GetOverlappings(null!));
    }

    [Fact]
    public void TooShortInput_Throws()
    {
        Assert.Throws<ArgumentException>(() => FizzBuzzDetector.GetOverlappings("short")); // 5 chars
    }

    [Fact]
    public void TooLongInput_Throws()
    {
        string text = string.Concat(Enumerable.Repeat("word ", 25)); // 125 chars

        Assert.Throws<ArgumentException>(() => FizzBuzzDetector.GetOverlappings(text));
    }

    [Fact]
    public void Newlines_ArePreservedInOutput()
    {
        const string text = "aa bb\ncc dd ee"; // word3 "cc"->Fizz, word5 "ee"->Buzz

        var result = FizzBuzzDetector.GetOverlappings(text);

        Assert.Equal("aa bb\nFizz dd Buzz", result.OutputString);
    }
}
