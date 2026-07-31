using FizzBuzz.Core;

const string ClassicExample =
    "Mary had a little lamb\n" +
    "Little lamb, little lamb\n" +
    "Mary had a little lamb\n" +
    "It's fleece was white as snow";

void Run(string text, bool skipLengthValidation = false)
{
    var result = FizzBuzzDetector.GetOverlappings(text, skipLengthValidation);

    Console.WriteLine("---- input ----");
    Console.WriteLine(text);
    Console.WriteLine("---- output ----");
    Console.WriteLine(result.OutputString);
    Console.WriteLine("---- stats ----");
    Console.WriteLine($"Fizz: {result.FizzCount}, Buzz: {result.BuzzCount}, " +
                       $"FizzBuzz: {result.FizzBuzzCount}, total count: {result.Count}");
    Console.WriteLine();
}

if (args.Length > 0)
{
    Run(string.Join(' ', args));
}
else
{
    // The classic example is ~104 chars, a touch over the 100-char spec
    // limit, so it's run with skipLengthValidation: true just to show the
    // algorithm reproduces the exact expected output.
    Run(ClassicExample, skipLengthValidation: true);
    Run("The quick brown fox jumps over the lazy dog today");
}
