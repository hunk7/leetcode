# LeetCode 151: Reverse Words in a String (Medium)

## Problem

Given a string `s`, reverse the **order of its words**. Remove leading and trailing spaces, and use exactly one space between adjacent words.

**Examples**

| Input | Output |
|---|---|
| `"the sky is blue"` | `"blue is sky the"` |
| `" hello world "` | `"world hello"` |
| `"a good example"` | `"example good a"` |

## C# Solution: Scan from Right to Left

This solution avoids creating an array of all the words. It scans backward, identifies each word, and appends it to the result.

```csharp
using System.Text;

public class Solution {
    public string ReverseWords(string s) {
        StringBuilder result = new StringBuilder();
        int i = s.Length - 1;

        while (i >= 0) {
            // Skip spaces after or between words.
            while (i >= 0 && s[i] == ' ') {
                i--;
            }

            if (i < 0) {
                break;
            }

            int end = i;

            // Find the beginning of this word.
            while (i >= 0 && s[i] != ' ') {
                i--;
            }

            // Add one separator only between words.
            if (result.Length > 0) {
                result.Append(' ');
            }

            result.Append(s, i + 1, end - i);
        }

        return result.ToString();
    }
}
```

## How It Works

1. Start at the end of the input string.
2. Skip spaces, including trailing spaces and repeated spaces between words.
3. Remember the last character's index as `end`.
4. Move left until reaching a space or the beginning of the string.
5. Append the word to `result`, adding a single space only if a previous word exists.
6. Repeat until the entire input has been processed.

## Dry Run

**Input:** `s = "  a good   example  "`

| Iteration | Word found scanning backward | Result after appending |
|---|---|---|
| 1 | `example` | `"example"` |
| 2 | `good` | `"example good"` |
| 3 | `a` | `"example good a"` |

**Output:** `"example good a"`

Notice that the algorithm skips all extra spaces and never adds a leading or trailing space.

## Complexity

- **Time: O(n)**, where `n = s.Length`. Each input character is examined a constant number of times.
- **Extra space: O(n)** for the output `StringBuilder` (and the returned string). The algorithm uses O(1) auxiliary variables besides output storage.

## Simpler Alternative: Split and Reverse

```csharp
using System;

public class Solution {
    public string ReverseWords(string s) {
        string[] words = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Array.Reverse(words);
        return string.Join(" ", words);
    }
}
```

This is concise and readable, but allocates an array of words and intermediate strings. Its time and extra-space complexity are both **O(n)**.

## LeetCode-Compatible Reversal Approach

LeetCode requires the exact signature `public string ReverseWords(string s)`. A method named `ReverseWordsInPlace(char[] chars)` alone will produce CS1061 because the judge calls `ReverseWords`.

The following version preserves the compact-then-reverse approach and works with LeetCode's C# driver:

```csharp
public class Solution {
    public string ReverseWords(string s) {
        char[] chars = s.ToCharArray();
        int read = 0;
        int write = 0;

        // Step 1: Remove extra spaces.
        while (read < chars.Length) {
            while (read < chars.Length && chars[read] == ' ') {
                read++;
            }

            if (read == chars.Length) {
                break;
            }

            if (write > 0) {
                chars[write++] = ' ';
            }

            while (read < chars.Length && chars[read] != ' ') {
                chars[write++] = chars[read++];
            }
        }

        // Step 2: Reverse the compacted text.
        Reverse(chars, 0, write - 1);

        // Step 3: Reverse each individual word.
        int start = 0;
        for (int i = 0; i <= write; i++) {
            if (i == write || chars[i] == ' ') {
                Reverse(chars, start, i - 1);
                start = i + 1;
            }
        }

        return new string(chars, 0, write);
    }

    private void Reverse(char[] chars, int left, int right) {
        while (left < right) {
            char temp = chars[left];
            chars[left] = chars[right];
            chars[right] = temp;
            left++;
            right--;
        }
    }
}
```

### Dry Run

**Input:** `s = "  hello   world  "`

| Step | Valid content |
|---|---|
| Original | `"  hello   world  "` |
| Compact spaces | `"hello world"` |
| Reverse compacted content | `"dlrow olleh"` |
| Reverse each word | `"world hello"` |

**Output:** `"world hello"`

### Complexity

- **Time: O(n)**. Compaction, full reversal, and word reversals each take linear time.
- **Space: O(n)** for `ToCharArray()` and the returned C# string. Reversals within the character array use **O(1) additional working space**.

### Follow-up: What About O(1) Extra Space?

If the input is already a mutable `char[]`, the compaction and reversal operations can be performed in place using O(1) auxiliary space. But LeetCode 151 supplies an immutable C# `string` and expects a new `string`, so the compatible implementation above requires O(n) space.

**Interview takeaway:** Match the platform's exact method signature. For C# strings, scanning backward with `StringBuilder` is a straightforward solution; compacting and reversing a character array is a useful way to demonstrate the in-place technique.
