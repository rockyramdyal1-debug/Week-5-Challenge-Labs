using System.Linq;

namespace ReturnNNumberMissingFromArray
{
    public class NumberMissingFromArray
    {
        static void Main(string[] args)
        {
            // Test case
            int[] arr = { 3, 0, 1 };
            Console.WriteLine($"Input array: [{string.Join(", ", arr)}]");
            int missingNumber = FindMissingNumber(arr);
            Console.WriteLine($"The missing number is: {missingNumber}");
            Console.WriteLine();

            // Test case
            int[] arr1 = { 0, 1 };
            Console.WriteLine($"Input array: [{string.Join(", ", arr1)}]");
            int missingNumber1 = FindMissingNumber(arr1);
            Console.WriteLine($"The missing number is: {missingNumber1}");
            Console.WriteLine();

            // Test case
            int[] arr2 = { 9, 6, 4, 2, 3, 5, 7, 0, 1 };
            Console.WriteLine($"Input array: [{string.Join(", ", arr2)}]");
            int missingNumber2 = FindMissingNumber(arr2);
            Console.WriteLine($"The missing number is: {missingNumber2}");
            Console.WriteLine();
        }
        // Function to find the missing number in the array
        static int FindMissingNumber(int[] arr)
        {
            
            int n = arr.Length; // the length of the array from 0 to n
            int expectedSum = n * (n + 1) / 2; // sum of first n natural numbers
            int actualSum = arr.Sum(); // sum of elements in the array
            return expectedSum - actualSum; // the missing number is the difference
        }
    }
};