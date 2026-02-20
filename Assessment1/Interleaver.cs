namespace Assessment1;

public static class Interleaver
{
    public const int MaxLength = 1000;

    public static string Interleave(string first, string second)
    {
        //I have opted to validate our inputs to harden our function making it very predictable
        Validate(first, second);
        
        var interleavedArray = first.Zip(second, (fc, sc) => new[] { fc, sc })
            .SelectMany(chars => chars)
            .ToArray();
        
        return new string(interleavedArray);

        static void Validate(string first, string second)
        {
            //Do not accept any inputs of zero length
            if (first is null || second is null || first.Length is 0 || second.Length is 0)
                throw new InvalidOperationException(nameof(InterleaveFailure.ZeroLengthInput));

            //Do not accept inputs of unequal length
            if (first.Length != second.Length)
                throw new InvalidOperationException(nameof(InterleaveFailure.UnequalLengthInput));

            //Ensure a sensible maximum length is obeyed - for very large strings we would need a different strategy
            if (first.Length > MaxLength || second.Length > MaxLength)
                throw new InvalidOperationException(nameof(InterleaveFailure.MaxLengthExceeded));
        }
    }

    //Simple flags to assert the exception thrown is what was expected.
    //Production code would command something more verbose.
    public enum InterleaveFailure
    {
        ZeroLengthInput,
        UnequalLengthInput,
        MaxLengthExceeded
    }
    
}