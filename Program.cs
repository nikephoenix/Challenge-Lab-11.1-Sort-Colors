/*Question 1

Given an array nums with n objects colored red, white, or blue, sort them in-place so that objects of the same color are adjacent, with the colors in the order red, white, and blue.

We will use the integers 0, 1, and 2 to represent the color red, white, and blue, respectively.

You must solve this problem without using the library's sort function.

Example 1:

Input: nums = [2,0,2,1,1,0]

Output: [0,0,1,1,2,2]

Example 2:

Input: nums = [2,0,1]

Output: [0,1,2]*/

using System;

public class SortColorsExercise
{
    public void SortColors(int[] nums)
    {
        int low = 0;
        int mid = 0;
        int high = nums.Length - 1;

        while (mid <= high)
        {
            if (nums[mid] == 0)
            {
                // Swap nums[low] and nums[mid]
                int temp = nums[low];
                nums[low] = nums[mid];
                nums[mid] = temp;
                low++;
                mid++;
            }
            else if (nums[mid] == 1)
            {
                mid++;
            }
            else
            { // nums[mid] == 2
                // Swap nums[mid] and nums[high]
                int temp = nums[mid];
                nums[mid] = nums[high];
                nums[high] = temp;
                high--;
            }
        }
    }
}

public class Program
{
    public static void Main()
    {
        SortColorsExercise solution = new SortColorsExercise();

        // Example 1
        int[] nums1 = { 2, 0, 2, 1, 1, 0 };
        solution.SortColors(nums1);
        Console.WriteLine("Example 1 Output:");
        Console.WriteLine("[{0}]", string.Join(",", nums1)); // Expected: [0,0,1,1,2,2]

        // Example 2
        int[] nums2 = { 2, 0, 1 };
        solution.SortColors(nums2);
        Console.WriteLine("\nExample 2 Output:");
        Console.WriteLine("[{0}]", string.Join(",", nums2)); // Expected: [0,1,2]
    }
}
