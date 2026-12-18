# LeetCode 135: Candy (Hard)

**Difficulty:** Hard  
**Pattern:** Greedy Algorithm, Two Passes  
**Time Complexity:** O(n)  
**Space Complexity:** O(n)

## 1. Understanding the Problem

You are given an array of ratings:

```csharp
ratings = [1, 0, 2];
```

Each child must receive candies according to two rules:

1. Every child must receive **at least 1 candy**.
2. A child with a higher rating than an adjacent child must receive **more candies than that neighbor**.

Your goal is to find the **minimum total number of candies** required.

**Important:** Children with equal ratings do not need equal numbers of candies.

## 2. Key Observation

Consider:

```text
Ratings: [1, 0, 2]
```

We need to satisfy both neighboring relationships:

- Child 0 has a higher rating than child 1, so child 0 needs more candies.
- Child 2 has a higher rating than child 1, so child 2 needs more candies.

The minimum valid distribution is:

```text
Ratings: [1, 0, 2]
Candies: [2, 1, 2]
```

**Total = 2 + 1 + 2 = 5**

## 3. C# Solution Using Greedy (Two Passes)

```csharp
public class Solution
{
    public int Candy(int[] ratings)
    {
        int n = ratings.Length;
        int[] candies = new int[n];

        Array.Fill(candies, 1);

        // Left to right
        for (int i = 1; i < n; i++)
        {
            if (ratings[i] > ratings[i - 1])
            {
                candies[i] = candies[i - 1] + 1;
            }
        }

        // Right to left
        for (int i = n - 2; i >= 0; i--)
        {
            if (ratings[i] > ratings[i + 1])
            {
                candies[i] = Math.Max(candies[i], candies[i + 1] + 1);
            }
        }

        int total = 0;

        foreach (int candy in candies)
        {
            total += candy;
        }

        return total;
    }
}
```

## 4. Why Do We Need Two Passes?

This is the most important concept in this problem.

### First pass: Left to Right

We ensure that whenever a child has a higher rating than the child on the left, they receive more candies.

```csharp
if (ratings[i] > ratings[i - 1])
{
    candies[i] = candies[i - 1] + 1;
}
```

However, this doesn't guarantee that children with higher ratings than their **right neighbors** receive more candies.

### Second pass: Right to Left

We fix the relationships with right neighbors.

```csharp
if (ratings[i] > ratings[i + 1])
{
    candies[i] = Math.Max(candies[i], candies[i + 1] + 1);
}
```

We use `Math.Max()` because we must preserve the requirements already satisfied during the first pass.

## 5. Step-by-Step Dry Run

**Input:**

```csharp
ratings = [1, 0, 2];
```

### Step 1: Initialize candies

Every child receives at least one candy.

```text
Ratings: [1, 0, 2]
Candies: [1, 1, 1]
```

### Step 2: Left-to-Right Pass

We compare each child with the previous child.

**Iteration 1: `i = 1`**

```csharp
ratings[1] > ratings[0]
0 > 1 // false
```

No change.

```text
Candies: [1, 1, 1]
```

**Iteration 2: `i = 2`**

```csharp
ratings[2] > ratings[1]
2 > 0 // true
```

Update:

```csharp
candies[2] = candies[1] + 1;
```

Result:

```text
Candies: [1, 1, 2]
```

### Step 3: Right-to-Left Pass

Now compare each child with the child on the right.

**Iteration 1: `i = 1`**

```csharp
ratings[1] > ratings[2]
0 > 2 // false
```

No change.

```text
Candies: [1, 1, 2]
```

**Iteration 2: `i = 0`**

```csharp
ratings[0] > ratings[1]
1 > 0 // true
```

Update:

```csharp
candies[0] = Math.Max(candies[0], candies[1] + 1);
```

Which becomes:

```csharp
candies[0] = Math.Max(1, 2);
candies[0] = 2;
```

Final distribution:

```text
Ratings: [1, 0, 2]
Candies: [2, 1, 2]
```

**Total candies = 5**

## 6. Example 2 Dry Run

**Input:**

```csharp
ratings = [1, 2, 2];
```

**Initially:**

```text
Candies: [1, 1, 1]
```

**Left-to-right pass:**

At `i = 1`:

```csharp
ratings[1] > ratings[0]
2 > 1 // true
```

Update:

```text
Candies: [1, 2, 1]
```

At `i = 2`:

```csharp
ratings[2] > ratings[1]
2 > 2 // false
```

No change.

**Right-to-left pass:**

Neither child has a higher rating than their right neighbor, so no updates are needed.

Final distribution:

```text
Ratings: [1, 2, 2]
Candies: [1, 2, 1]
```

**Total = 4**

## 7. Why Is `Math.Max()` Important?

Consider a slightly more complicated example:

```text
Ratings: [1, 3, 4, 5, 2]
```

After the left-to-right pass:

```text
Candies: [1, 2, 3, 4, 1]
```

During the right-to-left pass, we reach index 3.

```csharp
ratings[3] > ratings[4]
5 > 2 // true
```

We calculate:

```csharp
candies[3] = Math.Max(4, 1 + 1);
candies[3] = 4;
```

If we simply assigned:

```csharp
candies[3] = candies[4] + 1;
```

The result would be:

```text
Candies: [1, 2, 3, 2, 1]
```

This would violate the left-neighbor requirement because:

```text
ratings[3] = 5 > ratings[2] = 4
```

But:

```text
candies[3] = 2 < candies[2] = 3
```

Therefore, `Math.Max()` is necessary to preserve both conditions.

## 8. Complexity Analysis

### Time Complexity: O(n)

We perform four linear operations:

1. Initialize the candies array: O(n).
2. Left-to-right traversal: O(n).
3. Right-to-left traversal: O(n).
4. Calculate the total: O(n).

Overall:

**O(n) + O(n) + O(n) + O(n) = O(n)**

### Space Complexity: O(n)

We create an additional array:

```csharp
int[] candies = new int[n];
```

Therefore, space complexity is **O(n)**.

## 9. Interview Takeaways

| Concept | Explanation |
|---|---|
| Algorithm | Greedy |
| Technique | Two directional passes |
| First pass | Satisfy the left-neighbor condition |
| Second pass | Satisfy the right-neighbor condition |
| `Math.Max()` | Preserve previously satisfied conditions |
| Time complexity | O(n) |
| Space complexity | O(n) |

**Key Greedy Insight:**

The minimum valid candy distribution can be found by satisfying the left-neighbor and right-neighbor constraints separately, then ensuring both are preserved.

The two-pass greedy solution is the standard, interview-friendly approach to this problem.
