namespace Assessment2;

public static class PalindromeDetector
{
    public const int MaxLength = 1000;
    public const string Palindrome = "Palindrome";
    public const string NotPalindrome = "Not Palindrome";
    public static bool TryDetect(string? input, out string? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(input)) return false;
        if (input.Length > MaxLength) return false;
        var isPalindrome = true;
        for (var i = 0; i < input.Length/2; i++)
        {
            var j = input.Length - i - 1;
            if (input[i] == input[j]) continue;
            isPalindrome = false;
            break;
        }
        result = isPalindrome ? Palindrome : NotPalindrome;
        return true;
    }
}