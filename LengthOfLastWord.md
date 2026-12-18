# LeetCode 58: Length of Last Word (Easy)

## Problem
Given a string `s` consisting of words and spaces, return the length of the last word. A word is a maximal substring of non-space characters.

## C# Solution (Optimal Approach)

```csharp
public class Solution {
    public int LengthOfLastWord(string s) {
        int length = 0;
        int i = s.Length - 1;

        // Step 1: Skip trailing spaces
        while (i >= 0 && s[i] == ' ') {
            i--;
        }

        // Step 2: Count characters in the last word
        while (i >= 0 && s[i] != ' ') {
            length++;
            i--;
        }

        return length;
    }
}
```

## Explanation

We traverse the string **from right to left** because we only need the length of the last word.

1. Start at the last character of the string.
2. Skip any trailing spaces.
3. Count characters until we encounter a space or reach the beginning.
4. Return the count.

## Dry Run

**Input:**

```text
s = " fly me to the moon "
```

**Step 1: Skip trailing spaces**

- Start at index `19`, which contains a space.
- Decrement `i` to `18`, which contains `'n'`.

**Step 2: Count the last word**

| Index | Character | Length |
|---|---|---|
| 18 | n | 1 |
| 17 | o | 2 |
| 16 | o | 3 |
| 15 | m | 4 |
| 14 | Space | Stop |

**Output:**

```text
4
```

The last word is `"moon"`, which contains 4 characters.

## Complexity Analysis

| Complexity | Value | Explanation |
|---|---|---|
| Time | O(n) | In the worst case, we traverse the entire string. |
| Space | O(1) | Only two integer variables are used. |

## Why Is This Approach Optimal?

- No need to use `Split()`.
- No additional arrays or strings are created.
- We stop immediately after finding the last word.
- **O(1) auxiliary space**, making it more memory-efficient than splitting the string.

**Interview takeaway:** When a problem asks about the last element or word, consider traversing backward instead of processing the entire input.
