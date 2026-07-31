# FizzBuzzKata

Replaces every 3rd word of a string with `Fizz`, every 5th word with `Buzz`,
and every 15th word with `FizzBuzz`. .NET 8, no third-party packages in the
detection logic itself (only standard test tooling for the test project).

## Structure
```
src/
  FizzBuzz.Core/         FizzBuzzDetector class + FizzBuzzResult model
  FizzBuzz.Cli/          runnable console demo
tests/
  FizzBuzz.Core.Tests/   12 xUnit tests
```

## Run the demo
```bash
dotnet run --project src/FizzBuzz.Cli
# or with your own text:
dotnet run --project src/FizzBuzz.Cli -- one two three four five six seven
```

## Run the tests
```bash
dotnet test tests/FizzBuzz.Core.Tests
```

(No solution file is included — add one if you want, with
`dotnet new sln && dotnet sln add src/**/*.csproj tests/**/*.csproj`.)

## API
```csharp
using FizzBuzz.Core;

var result = FizzBuzzDetector.GetOverlappings("one two three four five");
result.OutputString;   // "one two Fizz four Buzz"
result.Count;           // 2  (total coincidences)
result.FizzCount;       // 1
result.BuzzCount;       // 1
result.FizzBuzzCount;   // 0
```

## Rules implemented
- `null` input → `ArgumentNullException`
- Length outside `[7, 100]` → `ArgumentException`
- Word position is counted across the whole string (newlines don't reset it)
- A "word" = whitespace-delimited token with at least one alphanumeric character;
  punctuation-only tokens (e.g. `--`) are skipped and not counted
- A replaced word loses any attached punctuation (`It's` → `FizzBuzz`);
  an unreplaced word keeps it (`lamb,` stays `lamb,`)
- All original whitespace/line breaks are preserved in the output

## Note on the spec's example
The classic "Mary had a little lamb..." example is ~104 characters — a few
over the stated 100-char max. The demo/tests call it with
`skipLengthValidation: true` purely to show the algorithm reproduces the
expected output; real inputs are still validated against 7–100 chars.

## What I'd extend first
1. **Configurable rules** — pass in a `Dictionary<int, string>` of
   divisor→replacement instead of hardcoding 3/5, so it generalizes to N-word rules.
2. **Unicode word detection** — `char.IsLetterOrDigit` already handles Unicode
   letters/digits reasonably well, but combining marks / other categories
   would need explicit handling for full correctness.
3. **Streaming input** — for much larger strings, use `IEnumerable<Token>`
   with `yield return` instead of building the full token list in memory.
4. **Minimal API wrapper** — thin ASP.NET Core endpoint around
   `GetOverlappings` if this needs to be a service instead of a library.
