namespace TextToolsLibrary;

public class TextProcessor
{
    public int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public string ToUpperCase(string text)
    {
        return text.ToUpper();
    }

    public bool IsPalindrome(string text)
    {
        string cleaned = new string(text
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLower)
            .ToArray());

        string reversed = new string(cleaned.Reverse().ToArray());

        return cleaned == reversed;
    }

    public string ReverseText(string text)
    {
        return new string(text.Reverse().ToArray());
    }

    public int CountVowels(string text)
    {
        string vowels = "aeiouyаеёиоуыэюяіїє";

        return text.ToLower().Count(c => vowels.Contains(c));
    }
}