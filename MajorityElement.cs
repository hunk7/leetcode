/* https://leetcode.com/problems/majority-element | Leetcode #169 - Majority Element */

public class Solution {
    public int MajorityElement(int[] nums) {
        int candidate = 0;
        int count = 0;
        foreach (int num in nums) {
            if (count == 0)
                candidate = num;
            count += (num == candidate) ? 1 : -1;
        }
        return candidate;
    }
}

/*
169. Majority Element

Given an array nums of size n, return the majority element.

The majority element is the element that appears more than ⌊n / 2⌋ times. You may assume that the majority element always exists in the array.

Example 1:

Input: nums = [3,2,3]
Output: 3
Example 2:

Input: nums = [2,2,1,1,1,2,2]
Output: 2
 
Constraints:

n == nums.length
1 <= n <= 5 * 104
-109 <= nums[i] <= 109
The input is generated such that a majority element will exist in the array. 

Follow-up: Could you solve the problem in linear time and in O(1) space?

Dry Run ~

nums = [2,2,1,1,1,2,2]
Initial:

candidate = 0
count = 0

num	count == 0?	candidate	Action	count2	Yes	2	count += 1	1
2	No	2	same as candidate	2
1	No	2	different, count -= 1	1
1	No	2	different, count -= 1	0
1	Yes	1	count += 1	1
2	No	1	different, count -= 1	0
2	Yes	2	count += 1	1

Final:

candidate = 2
count = 1

Return:
2

What's Actually Happening?

Think of count as a vote balance.

2 gets +1 vote
2 gets +1 vote
1 cancels one 2 vote
1 cancels another 2 vote

At this point:

count = 0


So we start fresh:

candidate = 1

Then:

2 cancels the 1 vote
count = 0


Start fresh again:

candidate = 2

No numbers remain to cancel it.

Because the majority element appears more than n/2 times, it can never be completely eliminated by all other elements combined. After all possible cancellations,
the majority element is the only one left standing.

Visual Cancellation
[2,2,1,1,1,2,2]

2 cancels 1
2 cancels 1

Remaining:
[2,1,2,2]

1 cancels 2

Remaining:
[2,2]

Answer = 2

This is why the Boyer-Moore Voting Algorithm works in O(n) time and O(1) space.
*/
