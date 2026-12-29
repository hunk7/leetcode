# 392. Is Subsequence

**Difficulty:** Easy  
**Topics:** Two Pointers, String, Dynamic Programming

## Problem Statement

Given two strings `s` and `t`, return `true` if `s` is a subsequence of `t`, or `false` otherwise.

A **subsequence** of a string is a new string that is formed from the original string by deleting some (can be none) of the characters without disturbing the relative positions of the remaining characters (i.e., `"ace"` is a subsequence of `"abcde"` while `"aec"` is not).

### Examples

* **Example 1:**
  * Input: `s = "abc"`, `t = "ahbgdc"`
  * Output: `true`
* **Example 2:**
  * Input: `s = "axc"`, `t = "ahbgdc"`
  * Output: `false`

### Constraints

* $0 \le s.\text{length} \le 100$
* $0 \le t.\text{length} \le 10^4$
* `s` and `t` consist only of lowercase English letters.

---

## Optimal C# Solution (Two Pointers - K&R Style)

Use two pointers: `i` for `s` and `j` for `t`. Scan `t` from left to right. Whenever `s[i]` matches `t[j]`, advance `i`. Always advance `j`. If `i` reaches `s.Length`, all characters of `s` were found in order within `t`.

```csharp
public class Solution {
    public bool IsSubsequence(string s, string t) {
        int i = 0; // pointer for s
        int j = 0; // pointer for t

        while (i < s.Length && j < t.Length) {
            if (s[i] == t[j]) {
                i++;
            }
            j++;
        }

        return i == s.Length;
    }
}
```

### Complexity Analysis

* **Time Complexity:** $O(|s| + |t|)$ — Each pointer traverses its string at most once.
* **Space Complexity:** $O(1)$ — Only two integer variables are used.

---

## Dry Run

Tracing `s = "abc"` (`s.Length = 3`) and `t = "ahbgdc"` (`t.Length = 6`):

| Step | `i` (`s[i]`) | `j` (`t[j]`) | Match? | Action |
| :--- | :--- | :--- | :--- | :--- |
| Start | `0` (`'a'`) | `0` (`'a'`) | — | Enter `while` loop (`0 < 3 && 0 < 6`) |
| 1 | `0` (`'a'`) | `0` (`'a'`) | Yes | `i` becomes `1`, `j` becomes `1` |
| 2 | `1` (`'b'`) | `1` (`'h'`) | No | `j` becomes `2` |
| 3 | `1` (`'b'`) | `2` (`'b'`) | Yes | `i` becomes `2`, `j` becomes `3` |
| 4 | `2` (`'c'`) | `3` (`'g'`) | No | `j` becomes `4` |
| 5 | `2` (`'c'`) | `4` (`'d'`) | No | `j` becomes `5` |
| 6 | `2` (`'c'`) | `5` (`'c'`) | Yes | `i` becomes `3`, `j` becomes `6` |
| End | `3` | `6` | — | Loop exits (`j == t.Length`); returns `3 == 3` (`true`) |

### Edge Case Note
If `s` is an empty string (`""`), the loop does not execute and `i == s.Length` evaluates to `0 == 0`, returning `true`.

---

## Follow-Up: Many Incoming `s` ($k \ge 10^9$)

If `t` is fixed and we receive many query strings `s`, preprocess `t` once by storing a sorted list of indices for each character. For each query `s`, use binary search to find the smallest occurrence index strictly greater than the previous matched index.

```csharp
using System.Collections.Generic;

public class SubsequenceChecker {
    private readonly Dictionary<char, List<int>> _positions = new();

    public SubsequenceChecker(string t) {
        for (int idx = 0; idx < t.Length; idx++) {
            char ch = t[idx];
            if (!_positions.TryGetValue(ch, out var list)) {
                list = new List<int>();
                _positions[ch] = list;
            }
            list.Add(idx);
        }
    }

    public bool IsSubsequence(string s) {
        int prevIndex = -1;

        foreach (char ch in s) {
            if (!_positions.TryGetValue(ch, out var indices)) {
                return false;
            }

            // Binary search for first index strictly greater than prevIndex
            int left = 0;
            int right = indices.Count;
            while (left < right) {
                int mid = left + (right - left) / 2;
                if (indices[mid] <= prevIndex) {
                    left = mid + 1;
                } else {
                    right = mid;
                }
            }

            if (left == indices.Count) {
                return false;
            }

            prevIndex = indices[left];
        }

        return true;
    }
}
```

* **Preprocessing:** $O(|t|)$ time and space.
* **Per Query:** $O(|s| \log |t|)$ worst-case time.
