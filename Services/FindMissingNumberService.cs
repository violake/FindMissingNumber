using FindMissingNumber.Interfaces;

namespace FindMissingNumber.Services
{
    public class FindMissingNumberService : IFindMissingNumber
    {
        public int FindMissingNumber(int[] nums)
        {
            int n = nums.Length;
            int expectedSum = n * (n + 1) / 2;
            int actualSum = nums.Sum();
            return expectedSum - actualSum;
        }
    }
}
