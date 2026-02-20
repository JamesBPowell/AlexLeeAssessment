namespace Assessment2;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Palindrome Detector ===");
        Console.WriteLine("Instructions: Type your input and press ENTER to determine if your input is a palindrome.");
        Console.WriteLine("Type 'exit' and press ENTER to exit the program.\n");
        
        while (true)
        {
            Console.Write("\nInput: ");
            var input = Console.ReadLine();
            
            if (input?.Trim().ToLower() == "exit") 
            {
                break; 
            }

            var success = PalindromeDetector.TryDetect(input, out var result);
            Console.WriteLine(success ? $"Output: {result}" : "Please enter a word (or 'exit' to quit).");
        }

        Console.WriteLine("\nGoodbye!");
    }
}