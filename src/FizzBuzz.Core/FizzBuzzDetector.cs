using System.Text;

namespace FizzBuzz.Core;

/// <summary>
/// Replaces every 3rd word of a string with "Fizz", every 5th word with "Buzz",
/// and every 15th word (both 3rd and 5th) with "FizzBuzz".
///
/// Rules:
/// - A "word" is a whitespace-delimited token containing at least one
///   alphanumeric character. Tokens made up entirely of punctuation/symbols
///   (e.g. "---") are left untouched and are NOT counted as words.
/// - Word position is counted continuously across the whole input string;
///   newlines are just another whitespace separator and do not reset the count.
/// - When a word IS replaced, the whole token (including any attached
///   punctuation, e.g. "It's" -> "FizzBuzz") is swapped out. Words that are
///   NOT replaced keep their original punctuation untouched (e.g. "lamb,"
///   stays "lamb,").
/// - All original whitespace (spaces, newlines, tabs) is preserved exactly.
/// - No LINQ/regex/split() shortcuts are used for the actual Fizz/Buzz
///   detection logic - just a character-by-character scan and modulo checks.
/// </summary>
public static class FizzBuzzDetector
{
    private const int MinLength = 7;
    private const int MaxLength = 100;

    /// <summary>
    /// Main entry point.
    /// </summary>
    /// <param name="s">Input string (7-100 chars per the task spec).</param>
    /// <param name="skipLengthValidation">
    /// Only for demoing inputs that fall outside the 7-100 range (e.g. the
    /// sample text from the task description, which is ~104 chars). Leave
    /// false for real/spec-compliant usage.
    /// </param>
    public static FizzBuzzResult GetOverlappings(string s, bool skipLengthValidation = false)
    {
        Validate(s, skipLengthValidation);

        int fizzCount = 0;
        int buzzCount = 0;
        int fizzBuzzCount = 0;
        int wordIndex = 0;

        var output = new StringBuilder(s.Length);

        foreach (var token in Tokenize(s))
        {
            if (token.IsSpace)
            {
                output.Append(token.Text);
                continue;
            }

            bool hasAlnum = false;
            foreach (char ch in token.Text)
            {
                if (IsAlnumChar(ch))
                {
                    hasAlnum = true;
                    break;
                }
            }

            if (!hasAlnum)
            {
                // punctuation-only token: skip, don't count as a word
                output.Append(token.Text);
                continue;
            }

            wordIndex++;

            if (wordIndex % 15 == 0)
            {
                output.Append("FizzBuzz");
                fizzBuzzCount++;
            }
            else if (wordIndex % 3 == 0)
            {
                output.Append("Fizz");
                fizzCount++;
            }
            else if (wordIndex % 5 == 0)
            {
                output.Append("Buzz");
                buzzCount++;
            }
            else
            {
                output.Append(token.Text);
            }
        }

        return new FizzBuzzResult(output.ToString(), fizzCount, buzzCount, fizzBuzzCount);
    }

    private static void Validate(string s, bool skipLengthValidation)
    {
        if (s is null)
        {
            throw new ArgumentNullException(nameof(s), "Input string cannot be null");
        }

        if (!skipLengthValidation && (s.Length < MinLength || s.Length > MaxLength))
        {
            throw new ArgumentException(
                $"Input string length must be between {MinLength} and {MaxLength} characters (got {s.Length})",
                nameof(s));
        }
    }

    // Manual character classification - not a "FizzBuzz-detection" helper,
    // just telling letters/digits apart from punctuation/symbols.
    private static bool IsAlnumChar(char ch) => char.IsLetterOrDigit(ch);

    private readonly struct Token
    {
        public bool IsSpace { get; }
        public string Text { get; }

        public Token(bool isSpace, string text)
        {
            IsSpace = isSpace;
            Text = text;
        }
    }

    /// <summary>
    /// Splits s into whitespace-run and non-whitespace-run chunks, preserving
    /// every character of the original string exactly (so the output can be
    /// rebuilt with identical spacing/line breaks).
    /// </summary>
    private static List<Token> Tokenize(string s)
    {
        var tokens = new List<Token>();
        var current = new StringBuilder();
        bool? currentIsSpace = null;

        foreach (char ch in s)
        {
            bool isSpace = char.IsWhiteSpace(ch);

            if (currentIsSpace is null)
            {
                currentIsSpace = isSpace;
                current.Append(ch);
            }
            else if (isSpace == currentIsSpace)
            {
                current.Append(ch);
            }
            else
            {
                tokens.Add(new Token(currentIsSpace.Value, current.ToString()));
                current.Clear();
                current.Append(ch);
                currentIsSpace = isSpace;
            }
        }

        if (current.Length > 0)
        {
            tokens.Add(new Token(currentIsSpace!.Value, current.ToString()));
        }

        return tokens;
    }
}
