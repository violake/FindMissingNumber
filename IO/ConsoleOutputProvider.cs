using FindMissingNumber.Interfaces;

namespace FindMissingNumber.IO
{
    public class ConsoleOutputWriter : IOutputWriter
    {
        public void WriteResult(int missingNum)
        {
            Console.WriteLine($"Missing number is: {missingNum}");
        }
    }
}