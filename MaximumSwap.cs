/* https://leetcode.com/problems/maximum-swap/ | Leetcode #670 - Maximum Swap */

public class Solution {
    public int MaximumSwap(int num) {
        char[] digits = num.ToString().ToCharArray();
        int[] last = new int[10];
        for(int i = 0; i < digits.Length; i++) {
            last[digits[i] - '0'] = i;
        }
        for(int i = 0; i< digits.Length; i++) {
            int currNum = digits[i] - '0';
            for(int d = 9; d > currNum; d--) {
                if(last[d] > i) {
                    (digits[i],digits[last[d]]) = (digits[last[d]],digits[i]);
                    return int.Parse(digits);
                }
            }
        }
        return num;
    }
}

/*
670. Maximum Swap

You are given an integer num. You can swap two digits at most once to get the maximum valued number.

Return the maximum valued number you can get.

Example 1:

Input: num = 2736
Output: 7236
Explanation: Swap the number 2 and the number 7.
Example 2:

Input: num = 9973
Output: 9973
Explanation: No swap.
 
Constraints:

0 <= num <= 108

Intuition ~

To maximize the number with at most one swap, we should make the leftmost digit as large as possible because digits on the left have the greatest impact on the overall value.
First, store the last occurrence of every digit (0-9). Then traverse the number from left to right. For each digit, check whether a larger digit exists later in the number by 
looking from 9 down to the current digit + 1. If a larger digit is found to the right, swap with its last occurrence and return immediately. Since only one swap is allowed,
the first beneficial swap produces the maximum possible number. If no such digit exists, the number is already optimal.

Example Dry Run: 2736
digits = [2, 7, 3, 6]
index    0  1  2  3


Build the last occurrence array:

last[2] = 0
last[3] = 2
last[6] = 3
last[7] = 1


Traverse from left to right:

i = 0
current digit = 2


Check for a larger digit from 9 down to 3:

9 -> not present
8 -> not present
7 -> found at index 1


Since:

last[7] = 1 > 0


swap digits at index 0 and 1.

Before swap:

[2, 7, 3, 6]


After swap:

[7, 2, 3, 6]


Result:

7236


Return immediately because only one swap is allowed.

Why It Works

The algorithm always tries to improve the most significant digit first. By swapping the current digit with the largest possible digit that appears later,
we achieve the maximum increase in value. Using the last occurrence ensures we swap with the rightmost instance of the larger digit, preserving larger digits in earlier positions.

Complexity
Time Complexity: O(n)
Space Complexity: O(1)


last has a fixed size of 10, so the extra space is constant regardless of input size.
*/
