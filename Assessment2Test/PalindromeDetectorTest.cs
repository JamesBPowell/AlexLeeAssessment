using Assessment2;

namespace Assessment2Test;

public class PalindromeDetectorTest
{
    [Fact]
    public void SingleCharIsPalindrome()
    {
        var success = PalindromeDetector.TryDetect("a", out var result);
        Assert.True(success);
        Assert.Equal(PalindromeDetector.Palindrome, result);
    }

    [Theory]
    [InlineData("madam", PalindromeDetector.Palindrome)]
    [InlineData("step on no pets", PalindromeDetector.Palindrome)]
    [InlineData("book", PalindromeDetector.NotPalindrome)]
    [InlineData("1221", PalindromeDetector.Palindrome)]
    [InlineData("12212", PalindromeDetector.NotPalindrome)]
    [InlineData("122 12", PalindromeDetector.NotPalindrome)]
    [InlineData("122 221", PalindromeDetector.Palindrome)]
    public void PalindromeBaseCases(string? input, string? expected)
    {
        var success = PalindromeDetector.TryDetect(input, out var result);
        Assert.True(success);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void MaxLengthInputSucceeds()
    {
        var maxLengthInput = GetRandomString(PalindromeDetector.MaxLength);
        var success = PalindromeDetector.TryDetect(maxLengthInput, out _);
        Assert.True(success);
        //No additional assertion for accuracy - the check would be tautological.
    }

    [Fact]
    public void AboveMaxLengthInputFails()
    {
        var aboveMaxLengthInput = GetRandomString(PalindromeDetector.MaxLength + 1);
        
        var success = PalindromeDetector.TryDetect(aboveMaxLengthInput, out _);
        Assert.False(success);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("")]
    public void NullOrWhiteSpaceInputFails(string? input)
    {
        var success = PalindromeDetector.TryDetect(input, out _);
        Assert.False(success);
    }
    
    private static string GetRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[Random.Shared.Next(s.Length)]).ToArray());
    }

}