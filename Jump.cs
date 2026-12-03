/* https://leetcode.com/problems/jump-game-ii/ | Leetcode #45 - Jump Game II */

public class Solution
{
    public int Jump(int[] nums)
    {
        // 2,3,1,1,4
        int jumps = 0;
        int currentEnd = 0;
        int farthest = 0;
        for (int i = 0; i < nums.Length - 1; i++)
        {
            farthest = Math.Max(farthest, i + nums[i]);
            if (i == currentEnd) {
                jumps++;
                currentEnd = farthest;
            }
        }
        return jumps;
    }
}

/*
45. Jump Game II

You are given a 0-indexed array of integers nums of length n. You are initially positioned at index 0.
Each element nums[i] represents the maximum length of a forward jump from index i. In other words, if you are at index i, you can jump to any index (i + j) where:

0 <= j <= nums[i] and
i + j < n
Return the minimum number of jumps to reach index n - 1. The test cases are generated such that you can reach index n - 1.

Example 1:

Input: nums = [2,3,1,1,4]
Output: 2
Explanation: The minimum number of jumps to reach the last index is 2. Jump 1 step from index 0 to 1, then 3 steps to the last index.
Example 2:

Input: nums = [2,3,0,1,4]
Output: 2

Constraints:

1 <= nums.length <= 104
0 <= nums[i] <= 1000
It's guaranteed that you can reach nums[n - 1].


Intuition ~

farthest = farthest index we can reach while exploring the current range.
currentEnd = end of the current jump range.
When we reach currentEnd, we've explored all positions reachable with the current number of jumps, so we must take another jump.
Update currentEnd to farthest.
Dry Run
nums = [2,3,1,1,4]

Initial:

jumps = 0
currentEnd = 0
farthest = 0

i = 0
farthest = max(0, 0+2) = 2

i == currentEnd (0)

jumps = 1
currentEnd = 2

Current range after 1 jump:

[1, 2]

i = 1
farthest = max(2, 1+3) = 4

i = 2
farthest = max(4, 2+1) = 4

i == currentEnd (2)

jumps = 2
currentEnd = 4

We've reached the last index range.

Answer = 2

Complexity
Time: O(n)
Space: O(1)

This greedy/BFS-range solution is the optimal approach expected in LeetCode interviews.

*/
