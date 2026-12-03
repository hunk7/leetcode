/* https://leetcode.com/problems/jump-game | Leetcode #55 - Jump Game */

public class Solution {
    public bool CanJump(int[] nums) {
        int furthest = 0;
        for(int i = 0; i < nums.Length; i++) {
            if(i > furthest) return false;
            furthest = Math.Max(furthest, i + nums[i]);
            if(furthest >= nums.Length - 1)
                return true;
        }
        return true;
    }
}

/*
55. Jump Game

You are given an integer array nums. You are initially positioned at the array's first index, and each element in the array represents your maximum jump length at that position.

Return true if you can reach the last index, or false otherwise.

Example 1:

Input: nums = [2,3,1,1,4]
Output: true
Explanation: Jump 1 step from index 0 to 1, then 3 steps to the last index.
Example 2:

Input: nums = [3,2,1,0,4]
Output: false
Explanation: You will always arrive at index 3 no matter what. Its maximum jump length is 0, which makes it impossible to reach the last index.
 
Constraints:

1 <= nums.length <= 104
0 <= nums[i] <= 105

Let's dry run the optimal greedy solution on the two examples ~

Example 1
nums = [2,3,1,1,4]

Index:  0 1 2 3 4
Value: [2,3,1,1,4]


Initialize:

farthest = 0

i = 0
i = 0
farthest = 0


Can we reach index 0?

0 <= 0 ✅


Update farthest:

farthest = max(0, 0 + 2)
         = 2

farthest = 2


Meaning:

We can reach at least up to index 2.

i = 1
i = 1
farthest = 2


Can we reach index 1?

1 <= 2 ✅


Update farthest:

farthest = max(2, 1 + 3)
         = 4

farthest = 4


Meaning:

We can now reach index 4.


Index 4 is the last index.

return true

Example 2
nums = [3,2,1,0,4]

Index:  0 1 2 3 4
Value: [3,2,1,0,4]


Initialize:

farthest = 0

i = 0
farthest = max(0, 0+3)
         = 3

farthest = 3


We can reach indices:

0,1,2,3

i = 1
farthest = max(3, 1+2)
         = 3


No improvement.

i = 2
farthest = max(3, 2+1)
         = 3


No improvement.

i = 3
nums[3] = 0


Update:

farthest = max(3, 3+0)
         = 3


Still:

farthest = 3

i = 4

Before updating:

i = 4
farthest = 3


Check:

i > farthest

4 > 3 ✅


This means:

We cannot even reach index 4.


So:

return false

The Key Insight

At every index, ask:

"Can I reach this index?"

If yes:

"Can this index help me reach even farther?"

Keep extending farthest.

For Example 1:

0 -> farthest = 2
1 -> farthest = 4
Reached end ✅


For Example 2:

0 -> farthest = 3
1 -> farthest = 3
2 -> farthest = 3
3 -> farthest = 3
4 cannot be reached ❌


The variable farthest represents:

"The farthest index I can reach using any jumps discovered so far."


That's the entire greedy idea.

*/
