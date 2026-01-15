using FindMissingNumber.Interfaces;

namespace FindMissingNumber.IO
{
    public class ConsoleInputProvider : IInputProvider
    {
        public int[] GetNumbers()
        {
            Console.WriteLine("Enter numbers separated by commas:");
            var input = Console.ReadLine() ?? string.Empty;

            return input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => int.Parse(x.Trim()))
                        .ToArray();
        }
    }
}
