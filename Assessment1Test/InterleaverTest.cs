using System.Diagnostics.CodeAnalysis;
using Assessment1;

namespace Assessment1Test;

[SuppressMessage("Usage", "xUnit1012:Null should only be used for nullable parameters")]
public class InterleaverTest
{
    [Fact]
    public void ShouldInterleaveBaseCase()
    {
        var result = Interleaver.Interleave("abc", "123");
        Assert.Equal("a1b2c3", result);
    }

    [Theory]
    [InlineData("", "123")]
    [InlineData("abc", "")]
    [InlineData(null, "abc")]
    [InlineData("abc", null)]
    public void ShouldNotInterleaveZeroLengthCase(string first, string second)
    {
        AssertExceptionCaughtAndMessageEquals(first, second, Interleaver.InterleaveFailure.ZeroLengthInput);
    }

    [Theory]
    [InlineData("abc", "1234")]
    [InlineData("abcd", "123")]
    public void ShouldNotInterleaveUnequalLengthCase(string first, string second)
    {
        AssertExceptionCaughtAndMessageEquals(first, second, Interleaver.InterleaveFailure.UnequalLengthInput);
    }
    
    [Fact]
    public void ShouldInterleaveMaxLengthCase()
    {
        var firstMaxLengthString = GetRandomString(Interleaver.MaxLength);
        var secondMaxLengthString = GetRandomString(Interleaver.MaxLength);
        
        _ = Interleaver.Interleave(firstMaxLengthString, secondMaxLengthString);
        //No assertions necessary, we are simply assuring the interleaver can handle the max length case without erroring.
        //Any assertion for accuracy here would be tautological.
    }

    [Fact]
    public void ShouldNotInterleaveMaxLengthExceededCase()
    {
        var firstOverMaxLengthString = GetRandomString(Interleaver.MaxLength + 1);
        var secondOverMaxLengthString = GetRandomString(Interleaver.MaxLength + 1);

        AssertExceptionCaughtAndMessageEquals(firstOverMaxLengthString, secondOverMaxLengthString,
            Interleaver.InterleaveFailure.MaxLengthExceeded);
        return;
    }

    private static string GetRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[Random.Shared.Next(s.Length)]).ToArray());
    }

    private static void AssertExceptionCaughtAndMessageEquals(string first, string second,
        Interleaver.InterleaveFailure failure)
    {
        var exceptionCaught = false;
        try
        {
            _ = Interleaver.Interleave(first, second);
        }
        catch (InvalidOperationException e)
        {
            exceptionCaught = true;
            Assert.Equal(failure.ToString(), e.Message);
        }

        Assert.True(exceptionCaught);
    }
}