/* https://leetcode.com/problems/remove-duplicates-from-sorted-array-ii | Leetcode #80 - Remove Duplicates from Sorted Array II */

public class Solution
{
    public int RemoveDuplicates(int[] nums)
    {
        int k = 0;
        foreach (int num in nums)
        {
            if (k < 2 || num != nums[k - 2])
            {
                nums[k] = num;
                k++;
            }
        }
        return k;
    }
}


/*
80. Remove Duplicates from Sorted Array II

You are given an integer array nums sorted in non-decreasing order, remove some duplicates in-place such that each unique element appears at most twice. The relative order of the elements
should be kept the same.

Since it is impossible to change the length of the array in some languages, you must instead have the result be placed in the first part of the array nums. More formally,
if there are k elements after removing the duplicates, then the first k elements of nums should hold the final result. It does not matter what you leave beyond the first k elements.

Return k after placing the final result in the first k slots of nums.

Do not allocate extra space for another array. You must do this by modifying the input array in-place with O(1) extra memory.

Custom Judge:

The judge will test your solution with the following code:

int[] nums = [...]; // Input array
int[] expectedNums = [...]; // The expected answer with correct length

int k = removeDuplicates(nums); // Calls your implementation

assert k == expectedNums.length;
for (int i = 0; i < k; i++) {
    assert nums[i] == expectedNums[i];
}
If all assertions pass, then your solution will be accepted.

Example 1:

Input: nums = [1,1,1,2,2,3]
Output: 5, nums = [1,1,2,2,3,_]
Explanation: Your function should return k = 5, with the first five elements of nums being 1, 1, 2, 2 and 3 respectively.
It does not matter what you leave beyond the returned k (hence they are underscores).
Example 2:

Input: nums = [0,0,1,1,1,1,2,3,3]
Output: 7, nums = [0,0,1,1,2,3,3,_,_]
Explanation: Your function should return k = 7, with the first seven elements of nums being 0, 0, 1, 1, 2, 3 and 3 respectively.
It does not matter what you leave beyond the returned k (hence they are underscores).
 

Constraints:

1 <= nums.length <= 3 * 104
-104 <= nums[i] <= 104
nums is sorted in non-decreasing order.

Interview Explanation ~

Because the array is already sorted, all duplicates appear next to each other. We use a pointer k to track the position where the next valid element should be placed.
As we iterate through the array, the first two elements are always allowed since each number can appear at most twice. For every subsequent element, we compare it with nums[k - 2], 
which represents the element two positions before the current insertion point. If they are different, it means the current number has appeared fewer than two times in the result so far, 
so we keep it by writing it to nums[k] and incrementing k. If they are the same, the current number would become a third occurrence, so we skip it. By overwriting the array
in place and maintaining only the valid elements in the first k positions, we satisfy the requirement using O(n) time and O(1) extra space.

*/
