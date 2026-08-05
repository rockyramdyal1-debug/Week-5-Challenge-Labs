namespace FindElementThatAppearsOnce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int[] nums = { 2, 2, 1 }; 
            int[] nums1 ={ 4, 1, 2, 1, 2,};
            int[] nums2 = { 1 };
            Console.WriteLine($"Input array: [{string.Join(", ", nums)}]");
            int result = FindSingleNumber(nums);
            Console.WriteLine($"The element that appears only once is: {result}");
            Console.WriteLine(); 
            Console.WriteLine($"Input array: [{string.Join(", ", nums1)}]");
            int result1 = FindSingleNumber(nums1);
            Console.WriteLine($"The element that appears only once is: {result1}");
            Console.WriteLine();
            Console.WriteLine($"Input array: [{string.Join(", ", nums2)}]");
            int result2 = FindSingleNumber(nums2);
            Console.WriteLine($"The element that appears only once is: {result2}");
        }
        public static int FindSingleNumber(int[] nums)
        {
            int singleNumber = 0;
            foreach (int num in nums)
            {
                singleNumber ^= num; // XOR operation
            }
            return singleNumber;
        }
    }
}
