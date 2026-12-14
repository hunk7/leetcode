/* https://leetcode.com/problems/product-of-array-except-self | Leetcode #238 - Product of Array Except Self */

public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] answer = new int[n];

        int prefix = 1;

        // Step 1: Calculate left products
        for (int i = 0; i < n; i++) {
            answer[i] = prefix;
            prefix *= nums[i];
        }

        int suffix = 1;

        // Step 2: Multiply right products
        for (int i = n - 1; i >= 0; i--) {
            answer[i] *= suffix;
            suffix *= nums[i];
        }

        return answer;
    }
}

/*
LeetCode 238: Product of Array Except Self

Difficulty: Medium
Approach: Prefix Product + Suffix Product
Time Complexity: O(n)
Extra Space: O(1), excluding the output array

1. Understanding the Problem

Given an array:

nums = [1, 2, 3, 4]


For each index, calculate the product of every element except the element at that index.

Index	Excluded	Calculation	Result
0	1	2 × 3 × 4	24
1	2	1 × 3 × 4	12
2	3	1 × 2 × 4	8
3	4	1 × 2 × 3	6

Output:

[24, 12, 8, 6]


Important constraints:

Cannot use division.
Must solve in O(n) time.
Follow-up asks for O(1) extra space.
2. Key Idea: Prefix and Suffix Products

For every index i, we need:

answer[i] = product of elements LEFT of i
          × product of elements RIGHT of i


For example:

nums = [1, 2, 3, 4]


At index 2, the element is 3.

Left product  = 1 × 2 = 2
Right product = 4

answer[2] = 2 × 4 = 8


We can calculate this using two passes.

3. Optimal C# Solution
public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        int[] answer = new int[n];

        int prefix = 1;

        // Step 1: Calculate left products
        for (int i = 0; i < n; i++) {
            answer[i] = prefix;
            prefix *= nums[i];
        }

        int suffix = 1;

        // Step 2: Multiply right products
        for (int i = n - 1; i >= 0; i--) {
            answer[i] *= suffix;
            suffix *= nums[i];
        }

        return answer;
    }
}

4. Dry Run

Input:

nums = [1, 2, 3, 4]

Step 1: Calculate Prefix Products

Initially:

prefix = 1
answer = [0, 0, 0, 0]


Execute:

for (int i = 0; i < n; i++) {
    answer[i] = prefix;
    prefix *= nums[i];
}

i	nums[i]	answer[i] = prefix	Updated prefix
0	1	1	1 × 1 = 1
1	2	1	1 × 2 = 2
2	3	2	2 × 3 = 6
3	4	6	6 × 4 = 24

After the first loop:

answer = [1, 1, 2, 6]


Notice:

answer[0] = 1 because nothing exists to its left.
answer[1] = 1 because only 1 exists to its left.
answer[2] = 2 because 1 × 2 = 2.
answer[3] = 6 because 1 × 2 × 3 = 6.

Important: We store prefix before multiplying the current element because the current element must be excluded.

Step 2: Calculate Suffix Products

Initially:

suffix = 1
answer = [1, 1, 2, 6]


Execute:

for (int i = n - 1; i >= 0; i--) {
    answer[i] *= suffix;
    suffix *= nums[i];
}


We traverse from right to left.

i	nums[i]	Existing answer[i]	suffix	New answer[i]
3	4	6	1	6 × 1 = 6
2	3	2	4	2 × 4 = 8
1	2	1	12	1 × 12 = 12
0	1	1	24	1 × 24 = 24

Final result:

answer = [24, 12, 8, 6]

5. Why Does This Work?

Consider index 2:

nums = [1, 2, 3, 4]
               ^


During the first loop:

answer[2] = 1 × 2 = 2


During the second loop:

suffix = 4
answer[2] = 2 × 4 = 8


Therefore:

answer[2] = 8


We successfully excluded nums[2], which is 3.

6. What Happens When the Array Contains Zero?

Consider Example 2:

nums = [-1, 1, 0, -3, 3]


First pass:

answer = [1, -1, -1, 0, 0]


Second pass produces:

answer = [0, 0, 9, 0, 0]


Why is index 2 equal to 9?

Because we exclude the zero:

(-1) × 1 × (-3) × 3 = 9


Every other position includes zero in its product, so the result is zero.

This approach handles zeros automatically without special conditions.

7. Complexity Analysis

Time Complexity: O(n)

We traverse the array twice:

First loop  = O(n)
Second loop = O(n)

Total = O(2n) = O(n)


Extra Space Complexity: O(1)

We use:

int n;
int prefix;
int suffix;


Only a constant number of variables.

The answer array requires O(n) space, but the problem explicitly excludes the output array from extra-space analysis.

Therefore:

Time: O(n) | Extra Space: O(1)

8. Interview Takeaway

Remember this formula:

Product Except Self = Left Product × Right Product

The trick is:

Traverse left to right, storing prefix products in answer.
Traverse right to left, multiplying suffix products into answer.
Never include the current element in either product.

This is the optimal solution and satisfies all the problem's requirements.


*/
