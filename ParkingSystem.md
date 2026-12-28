# LeetCode 1603: Design Parking System (Easy)

**Approach:** Array + OOP (Constructor)  
**Time Complexity:** O(1) per `AddCar()` call  
**Space Complexity:** O(1)

## 1. C# Solution (LeetCode Compatible)

```csharp
public class ParkingSystem
{
    private int[] slots;

    public ParkingSystem(int big, int medium, int small)
    {
        slots = new int[] { big, medium, small };
    }

    public bool AddCar(int carType)
    {
        int index = carType - 1;

        if (slots[index] == 0)
        {
            return false;
        }

        slots[index]--;
        return true;
    }
}
```

## 2. Explanation

We use an integer array to store the available parking slots.

| Index | Car Type | Parking Slots |
|---|---|---|
| 0 | Big (1) | big |
| 1 | Medium (2) | medium |
| 2 | Small (3) | small |

**Why `carType - 1`?**

Arrays use zero-based indexing, but car types start from 1.

- Big car: `1 - 1 = 0`
- Medium car: `2 - 1 = 1`
- Small car: `3 - 1 = 2`

When a car arrives:

1. Find its parking slot index.
2. Check whether slots are available.
3. If no slots are available, return `false`.
4. Otherwise, decrease the available slots by 1 and return `true`.

## 3. Dry Run

**Input:**

```csharp
ParkingSystem parkingSystem = new ParkingSystem(1, 1, 0);

Console.WriteLine(parkingSystem.AddCar(1)); // True
Console.WriteLine(parkingSystem.AddCar(2)); // True
Console.WriteLine(parkingSystem.AddCar(3)); // False
Console.WriteLine(parkingSystem.AddCar(1)); // False
```

**Initial parking slots:**

```text
Big    = 1
Medium = 1
Small  = 0
```

**Execution:**

| Step | Operation | Slots After Operation | Result |
|---|---|---|---|
| 1 | AddCar(1) | [0, 1, 0] | true |
| 2 | AddCar(2) | [0, 0, 0] | true |
| 3 | AddCar(3) | [0, 0, 0] | false |
| 4 | AddCar(1) | [0, 0, 0] | false |

**Final Output:**

```text
True
True
False
False
```

## 4. Alternative: Using Individual Variables

If you prefer a solution without arrays:

```csharp
public class ParkingSystem
{
    private int big;
    private int medium;
    private int small;

    public ParkingSystem(int big, int medium, int small)
    {
        this.big = big;
        this.medium = medium;
        this.small = small;
    }

    public bool AddCar(int carType)
    {
        if (carType == 1 && big > 0)
        {
            big--;
            return true;
        }

        if (carType == 2 && medium > 0)
        {
            medium--;
            return true;
        }

        if (carType == 3 && small > 0)
        {
            small--;
            return true;
        }

        return false;
    }
}
```

## 5. Complexity Analysis

| Complexity | Value | Reason |
|---|---|---|
| Time | O(1) | Each operation performs a fixed number of checks. |
| Space | O(1) | Only three parking slot counts are stored. |

## 6. Interview Recommendation

**Use the array-based solution.**

It's shorter, cleaner, and demonstrates:

- Object-oriented programming using classes and constructors.
- Encapsulation using private fields.
- Array indexing.
- State management across method calls.
- Constant-time operations.

**Important:** This is a stateful design problem. Each successful `AddCar()` call permanently reduces the available parking count for that car type.

Both solutions are correct and accepted approaches for LeetCode 1603.
