# LeetCode 12: Integer to Roman (Medium)

**Difficulty:** Medium  
**Pattern:** Greedy Algorithm  
**Time Complexity:** O(1)  
**Space Complexity:** O(1)

## 1. Understanding the Problem

Given an integer `num`, convert it into a Roman numeral. The input satisfies `1 <= num <= 3999`.

| Symbol | Value |
|---|---:|
| I | 1 |
| V | 5 |
| X | 10 |
| L | 50 |
| C | 100 |
| D | 500 |
| M | 1000 |

Roman numerals are generally written from largest to smallest.

```text
58 = 50 + 5 + 3
50 = L
 5 = V
 3 = III
Result = LVIII
```

However, certain numbers use **subtractive notation**.

## 2. Understanding Subtractive Notation

Instead of repeating a symbol four times, Roman numerals use subtraction.

| Value | Roman Numeral | Explanation |
|---|---|---|
| 4 | IV | 5 - 1 |
| 9 | IX | 10 - 1 |
| 40 | XL | 50 - 10 |
| 90 | XC | 100 - 10 |
| 400 | CD | 500 - 100 |
| 900 | CM | 1000 - 100 |

```text
4  = IV  (not IIII)
9  = IX  (not VIIII)
40 = XL  (not XXXX)
90 = XC  (not LXXXX)
```

**Important:** These six subtractive combinations must be handled explicitly.

## 3. Key Observation: Greedy Approach

Repeatedly select the **largest Roman numeral value that does not exceed the remaining number**. Include the six subtractive combinations in the lookup table.

| Value | Symbol |
|---:|---|
| 1000 | M |
| 900 | CM |
| 500 | D |
| 400 | CD |
| 100 | C |
| 90 | XC |
| 50 | L |
| 40 | XL |
| 10 | X |
| 9 | IX |
| 5 | V |
| 4 | IV |
| 1 | I |

The values are arranged in descending order.

## 4. C# Solution (K&R Style)

```csharp
using System.Text;

public class Solution {
    public string IntToRoman(int num) {
        int[] values = {
            1000, 900, 500, 400, 100, 90, 50,
            40, 10, 9, 5, 4, 1
        };

        string[] symbols = {
            "M", "CM", "D", "CD", "C", "XC", "L",
            "XL", "X", "IX", "V", "IV", "I"
        };

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < values.Length; i++) {
            while (num >= values[i]) {
                result.Append(symbols[i]);
                num -= values[i];
            }
        }

        return result.ToString();
    }
}
```

## 5. Step-by-Step Dry Run: `num = 3749`

Initially:

```text
num = 3749
result = ""
```

### Step 1: Process 1000 (M)

The `while (num >= 1000)` loop runs three times:

```text
3749 - 1000 = 2749   result = "M"
2749 - 1000 = 1749   result = "MM"
1749 - 1000 = 749    result = "MMM"
```

### Step 2: Process 900 (CM)

`749 < 900`, so skip.

### Step 3: Process 500 (D)

```text
749 - 500 = 249
result = "MMMD"
```

### Step 4: Process 400 (CD)

`249 < 400`, so skip.

### Step 5: Process 100 (C)

```text
249 - 100 = 149   result = "MMMDC"
149 - 100 = 49    result = "MMMDCC"
```

### Step 6: Process 90 (XC) and 50 (L)

`49 < 90` and `49 < 50`, so skip both.

### Step 7: Process 40 (XL)

```text
49 - 40 = 9
result = "MMMDCCXL"
```

### Step 8: Process 10 (X)

`9 < 10`, so skip.

### Step 9: Process 9 (IX)

```text
9 - 9 = 0
result = "MMMDCCXLIX"
```

The remaining number is zero, so the conversion is complete.

**Output: `"MMMDCCXLIX"`**

## 6. Dry-Run Summary

| Step | Value Selected | Roman Symbol | Remaining Number | Result |
|---|---:|---|---:|---|
| 1 | 1000 | M | 2749 | M |
| 2 | 1000 | M | 1749 | MM |
| 3 | 1000 | M | 749 | MMM |
| 4 | 500 | D | 249 | MMMD |
| 5 | 100 | C | 149 | MMMDC |
| 6 | 100 | C | 49 | MMMDCC |
| 7 | 40 | XL | 9 | MMMDCCXL |
| 8 | 9 | IX | 0 | MMMDCCXLIX |

## 7. Example 2: `num = 58`

```text
58 = 50 + 5 + 3
```

| Value | Symbol | Remaining |
|---:|---|---:|
| 50 | L | 8 |
| 5 | V | 3 |
| 1 | I | 2 |
| 1 | I | 1 |
| 1 | I | 0 |

**Output: `"LVIII"`**

## 8. Example 3: `num = 1994`

```text
1994 = 1000 + 900 + 90 + 4
```

| Value | Symbol |
|---:|---|
| 1000 | M |
| 900 | CM |
| 90 | XC |
| 4 | IV |

**Output: `"MCMXCIV"`**

## 9. Why Does the Greedy Algorithm Work?

The greedy algorithm selects the largest valid Roman numeral value that fits the remaining number. Including the six subtractive forms prevents invalid repetitions.

For example, `90` must be represented as `XC`, not `LXXXX`. Because `90 = XC` appears in the lookup table before `50 = L`, the algorithm chooses `XC` immediately.

Similarly:

```text
400 = CD
900 = CM
40  = XL
9   = IX
```

The descending lookup table handles the valid Roman numeral forms without complex conditional branches.

## 10. Complexity Analysis

### Time Complexity: O(1)

The lookup table contains exactly **13 entries**. Since `num` is restricted to `1..3999`, the total number of `while`-loop iterations is bounded by a constant.

**Time Complexity: O(1)** for the given constraints.

### Space Complexity: O(1)

We use two fixed-size lookup arrays and a `StringBuilder` whose maximum output length is bounded by the input range.

**Space Complexity: O(1)** for the given constraints.

## 11. Interview Takeaways

| Concept | Explanation |
|---|---|
| Algorithm | Greedy |
| Data Structure | Two lookup arrays |
| Strategy | Select the largest valid value |
| Special Cases | Six subtractive combinations |
| Time Complexity | O(1) |
| Space Complexity | O(1) |

**Key Greedy Insight:** Always subtract the largest valid Roman numeral value from the remaining number and append its symbol to the result.

By including subtractive combinations in the lookup table, we avoid complicated conditional statements. The greedy approach is simple, efficient, and interview-friendly.
