# LeetCode 134: Gas Station

**Difficulty:** Medium  
**Pattern:** Greedy Algorithm  
**Time Complexity:** O(n)  
**Space Complexity:** O(1)

## 1. Problem Understanding

There are `n` gas stations on a circular route. At station `i`:

- `gas[i]` is the amount of fuel you can collect.
- `cost[i]` is the fuel needed to reach the next station `(i + 1) % n`.
- You start with an empty tank at a station of your choice.
- Unused fuel carries over to later stations, and the tank has unlimited capacity.

Return the index of the station from which you can complete one clockwise circuit, or `-1` if no such station exists. The problem guarantees a unique answer whenever a solution exists.

**Example 1**

```text
gas  = [1, 2, 3, 4, 5]
cost = [3, 4, 5, 1, 2]
Output: 3
```

**Example 2**

```text
gas  = [2, 3, 4]
cost = [3, 4, 3]
Output: -1
```

## 2. Key Observation

Compute the net fuel gained or lost at each station: `gas[i] - cost[i]`.

| Station | Gas | Cost | Difference |
|---|---:|---:|---:|
| 0 | 1 | 3 | -2 |
| 1 | 2 | 4 | -2 |
| 2 | 3 | 5 | -2 |
| 3 | 4 | 1 | +3 |
| 4 | 5 | 2 | +3 |

A positive difference at one station does **not** by itself guarantee a valid starting point. What matters is that the running fuel balance never drops below zero during the complete trip.

Two facts make a greedy solution possible:

1. If `sum(gas) < sum(cost)`, no starting station can work.
2. If a candidate start fails at station `i`, every station from that candidate through `i` can be ruled out. The next candidate is `i + 1`.

## 3. C# Solution (Greedy)

```csharp
public class Solution
{
    public int CanCompleteCircuit(int[] gas, int[] cost)
    {
        int totalGas = 0;
        int currentGas = 0;
        int start = 0;

        for (int i = 0; i < gas.Length; i++)
        {
            int difference = gas[i] - cost[i];

            totalGas += difference;
            currentGas += difference;

            if (currentGas < 0)
            {
                start = i + 1;
                currentGas = 0;
            }
        }

        return totalGas >= 0 ? start : -1;
    }
}
```

### What each variable means

- `totalGas`: Net fuel across **all** stations. It tells us whether any solution is possible.
- `currentGas`: Net fuel accumulated since the current candidate `start`.
- `start`: Index of the current candidate starting station.
- `difference`: Net fuel gained or lost after collecting gas at station `i` and paying the cost to the next station.

When `currentGas` becomes negative, the candidate cannot reach the next station. We move `start` to `i + 1` and reset `currentGas` to zero. We **do not** reset `totalGas`, because the global feasibility check must include every station.

## 4. Step-by-Step Dry Run

Input:

```csharp
int[] gas = { 1, 2, 3, 4, 5 };
int[] cost = { 3, 4, 5, 1, 2 };
```

Initial values:

```text
totalGas = 0
currentGas = 0
start = 0
```

### Iteration 1: `i = 0`

```text
difference = 1 - 3 = -2
totalGas = -2
currentGas = -2
```

Because `currentGas < 0`, station 0 fails:

```text
start = 1
currentGas = 0
```

### Iteration 2: `i = 1`

```text
difference = 2 - 4 = -2
totalGas = -4
currentGas = -2
```

Because `currentGas < 0`, station 1 fails:

```text
start = 2
currentGas = 0
```

### Iteration 3: `i = 2`

```text
difference = 3 - 5 = -2
totalGas = -6
currentGas = -2
```

Because `currentGas < 0`, station 2 fails:

```text
start = 3
currentGas = 0
```

### Iteration 4: `i = 3`

```text
difference = 4 - 1 = 3
totalGas = -3
currentGas = 3
start = 3
```

The balance is nonnegative, so we keep station 3 as the candidate.

### Iteration 5: `i = 4`

```text
difference = 5 - 2 = 3
totalGas = 0
currentGas = 6
start = 3
```

The loop ends. Since `totalGas >= 0`, the answer is `start = 3`.

### Dry-run summary

| `i` | Difference | `totalGas` | `currentGas` after reset | `start` |
|---|---:|---:|---:|---:|
| 0 | -2 | -2 | 0 | 1 |
| 1 | -2 | -4 | 0 | 2 |
| 2 | -2 | -6 | 0 | 3 |
| 3 | +3 | -3 | 3 | 3 |
| 4 | +3 | 0 | 6 | 3 |

**Output: `3`**

## 5. Why the Greedy Algorithm Works

### Rule 1: Insufficient total fuel means no solution

For Example 2:

```text
gas  = [2, 3, 4]   Total = 9
cost = [3, 4, 3]   Total = 10
```

The route requires 10 units, but only 9 are available. Changing the starting point cannot create more fuel, so the answer is `-1`.

### Rule 2: When a candidate fails, skip all stations up to the failure

Suppose our current candidate is station `s`, and the tank first becomes negative after processing station `i`.

- From `s`, we reached every station between `s` and `i`, so the accumulated balance before each of those stations was nonnegative.
- If we instead started at any intermediate station `k`, we would lose the nonnegative fuel accumulated from `s` through `k - 1`.
- Because the full balance from `s` through `i` is negative, the balance from `k` through `i` must also be negative.

Therefore, **none of `s, s + 1, ..., i` can be a valid starting station**. The next candidate can safely be `i + 1`.

If total net fuel is nonnegative, the final candidate can also complete the wraparound portion of the circuit. The negative balance before that candidate is offset by the nonnegative balance accumulated from the candidate through the end.

This lets us find the answer in a single pass instead of testing each starting station separately.

## 6. Verify the Final Answer

Start at station 3 with an empty tank. At each station, collect its gas, then pay the cost to travel to the next station.

| Station | Gas collected | Travel cost | Fuel remaining after travel |
|---|---:|---:|---:|
| 3 | 4 | 1 | 3 |
| 4 | 5 | 2 | 6 |
| 0 | 1 | 3 | 4 |
| 1 | 2 | 4 | 2 |
| 2 | 3 | 5 | 0 |

We return to station 3 without ever running out of fuel. **Answer: `3`.**

## 7. Complexity Analysis

### Time: O(n)

We process each station exactly once, performing constant-time operations per station.

### Space: O(1)

We use a fixed number of integer variables and no auxiliary arrays or collections.

## 8. Interview Takeaways

| Variable | Purpose |
|---|---|
| `totalGas` | Checks whether the entire circuit has enough fuel. |
| `currentGas` | Checks whether the current candidate start remains viable. |
| `start` | Stores the next possible starting station. |

**Key greedy insight:** If you cannot reach station `i + 1` from your candidate starting station, eliminate every station from that candidate through `i` and try `i + 1`.

- Brute force: **O(n²)** time, testing every starting station.
- Greedy: **O(n)** time and **O(1)** extra space.

**Edge case:** For `n = 1`, the method returns `0` if `gas[0] >= cost[0]`; otherwise it returns `-1`.
