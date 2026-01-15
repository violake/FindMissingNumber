using FindMissingNumber.Services;
using FindMissingNumber.IO;

namespace FindMissingNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Find Missing Number");
            var inputProvider = new ConsoleInputProvider();
            var finder = new FindMissingNumberService();
            var outputWriter = new ConsoleOutputWriter();

            var nums = inputProvider.GetNumbers();
            var missingNum = finder.FindMissingNumber(nums);
            outputWriter.WriteResult(missingNum);
        }
    }
}
