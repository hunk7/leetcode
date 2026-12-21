# Leetcode 146. LRU Cache: Optimal C# Solution & Dry Run

## Problem
Implement an **LRU (Least Recently Used) Cache** supporting:

- `Get(key)`: Return the value if present, otherwise `-1`. A successful lookup makes the key **most recently used**.
- `Put(key, value)`: Insert or update a key, making it **most recently used**. If inserting a new key into a full cache, remove the **least recently used** key first.
- Both operations must take **O(1) average time**.

## Core idea: Dictionary + Doubly Linked List

A dictionary provides average **O(1)** lookup of a key's linked-list node. A doubly linked list provides **O(1)** removal and reinsertion of a known node.

- **Head (`list.First`)**: Most recently used (MRU).
- **Tail (`list.Last`)**: Least recently used (LRU).
- Each list node stores `(key, value)` so eviction can remove the corresponding dictionary entry.
- The dictionary maps `key` to the **actual node**, not merely its value.

### Why not use only a dictionary or only a list?

- A dictionary alone does not maintain recency order.
- A linked list alone requires O(n) to find a key.
- Together, they provide fast lookup and fast recency updates.

## Optimal C# Code

```csharp
using System.Collections.Generic;

public class LRUCache {
    private readonly int capacity;
    private readonly Dictionary<int, LinkedListNode<(int key, int value)>> cache = new();
    private readonly LinkedList<(int key, int value)> list = new();

    public LRUCache(int capacity) {
        this.capacity = capacity;
    }

    public int Get(int key) {
        if (!cache.TryGetValue(key, out var node)) {
            return -1;
        }

        list.Remove(node);
        list.AddFirst(node);
        return node.Value.value;
    }

    public void Put(int key, int value) {
        if (cache.TryGetValue(key, out var node)) {
            node.Value = (key, value);
            list.Remove(node);
            list.AddFirst(node);
            return;
        }

        if (cache.Count == capacity) {
            int lruKey = list.Last.Value.key;
            list.RemoveLast();
            cache.Remove(lruKey);
        }

        cache[key] = list.AddFirst((key, value));
    }
}
```

> **Naming note:** The supplied code uses `Get` and `Put`, following C# naming conventions. On platforms requiring lowercase method names (`get` and `put`), use the exact signatures expected by that platform. LeetCode's C# template uses `Get` and `Put`.

## Code explanation

### Fields and constructor

```csharp
private readonly int capacity;
```
Stores the maximum number of keys. `readonly` means the field is assigned during initialization and not reassigned later.

```csharp
private readonly Dictionary<int, LinkedListNode<(int key, int value)>> cache = new();
```
Maps each key to its linked-list node. For example, `cache[3]` points directly to the node containing `(3, 30)`.

```csharp
private readonly LinkedList<(int key, int value)> list = new();
```
Maintains usage order from MRU at the front to LRU at the back.

```csharp
public LRUCache(int capacity) {
    this.capacity = capacity;
}
```
Stores the provided positive capacity.

### `Get(key)`

1. `TryGetValue` looks up the key in average O(1).
2. If absent, return `-1` without changing the list.
3. If present, `Remove(node)` detaches that exact node in O(1).
4. `AddFirst(node)` moves it to MRU in O(1).
5. Return the node's stored value.

**Important:** `Get` changes recency even though it does not change the stored value.

### `Put(key, value)` when the key exists

1. Find the existing node through the dictionary.
2. Replace its tuple with `(key, value)`.
3. Move the same node to the front.
4. Return. **Do not increase the cache size or evict another key.**

### `Put(key, value)` when the key is new

1. If `cache.Count == capacity`, the cache is full.
2. `list.Last.Value.key` reads the LRU key from the tail.
3. `list.RemoveLast()` removes its list node.
4. `cache.Remove(lruKey)` removes the matching dictionary entry.
5. `list.AddFirst((key, value))` inserts the new MRU node and returns it.
6. Save that node reference in `cache[key]`.

**Invariant after every operation:** Each dictionary entry points to exactly one list node, and the list is ordered MRU to LRU.

## Dry run 1: Given example (capacity = 2)

**Notation:** `[1:1, 2:2]` means `1:1` is MRU and `2:2` is LRU. The leftmost item is always the front of the list.

| Step | Operation | Return | Cache order (MRU → LRU) | Explanation |
|---:|---|---:|---|---|
| 1 | `new LRUCache(2)` | `null` | `[]` | Empty cache, capacity 2. |
| 2 | `Put(1, 1)` | `null` | `[1:1]` | Insert key 1 at front. |
| 3 | `Put(2, 2)` | `null` | `[2:2, 1:1]` | Key 2 becomes MRU; key 1 is LRU. |
| 4 | `Get(1)` | `1` | `[1:1, 2:2]` | Key 1 exists; move it to front. |
| 5 | `Put(3, 3)` | `null` | `[3:3, 1:1]` | Full: evict tail key 2, insert key 3. |
| 6 | `Get(2)` | `-1` | `[3:3, 1:1]` | Key 2 was evicted; no change. |
| 7 | `Put(4, 4)` | `null` | `[4:4, 3:3]` | Full: evict tail key 1, insert key 4. |
| 8 | `Get(1)` | `-1` | `[4:4, 3:3]` | Key 1 was evicted; no change. |
| 9 | `Get(3)` | `3` | `[3:3, 4:4]` | Move key 3 to front. |
| 10 | `Get(4)` | `4` | `[4:4, 3:3]` | Move key 4 to front. |

**Output:**

```text
[null, null, null, 1, null, -1, null, -1, 3, 4]
```

### Zoom in: `Put(3, 3)`

Before: `[1:1, 2:2]` and dictionary keys `{1, 2}`.

1. Key 3 is absent.
2. `cache.Count == capacity` is `2 == 2`, so eviction is required.
3. `list.Last.Value.key` gives `2`.
4. Remove the tail node `(2, 2)` and delete dictionary key `2`.
5. Insert `(3, 3)` at the front and store its node under dictionary key `3`.

After: `[3:3, 1:1]` and dictionary keys `{1, 3}`.

## Dry run 2: Updating an existing key (capacity = 2)

This example highlights that **updating a key also refreshes its recency**, without creating a duplicate node.

```csharp
LRUCache cache = new LRUCache(2);
cache.Put(1, 10);
cache.Put(2, 20);
cache.Put(1, 15);
cache.Put(3, 30);
int a = cache.Get(1);
int b = cache.Get(2);
int c = cache.Get(3);
```

| Step | Operation | Return | Cache order (MRU → LRU) | Explanation |
|---:|---|---:|---|---|
| 1 | `new LRUCache(2)` | `null` | `[]` | Empty cache. |
| 2 | `Put(1, 10)` | `null` | `[1:10]` | Insert key 1. |
| 3 | `Put(2, 20)` | `null` | `[2:20, 1:10]` | Insert key 2; key 1 becomes LRU. |
| 4 | `Put(1, 15)` | `null` | `[1:15, 2:20]` | Update value 10 → 15; move key 1 to MRU. Size stays 2. |
| 5 | `Put(3, 30)` | `null` | `[3:30, 1:15]` | Evict LRU key 2, not key 1. |
| 6 | `Get(1)` | `15` | `[1:15, 3:30]` | Key 1 exists; move to front. |
| 7 | `Get(2)` | `-1` | `[1:15, 3:30]` | Key 2 was evicted. |
| 8 | `Get(3)` | `30` | `[3:30, 1:15]` | Key 3 exists; move to front. |

**Results:** `a = 15`, `b = -1`, `c = 30`.

### Zoom in: `Put(1, 15)`

Before: `[2:20, 1:10]`.

1. Dictionary lookup finds the **existing** node for key 1.
2. `node.Value = (1, 15)` updates its stored value.
3. `list.Remove(node)` detaches the node from the tail.
4. `list.AddFirst(node)` reuses the same node at the front.
5. The method returns without inserting a new node or evicting anything.

After: `[1:15, 2:20]`.

## Complexity analysis

Let `C` be the cache capacity.

| Operation | Average time | Reason |
|---|---|---|
| Constructor | O(1) | Stores capacity; initializes empty collections. |
| `Get` | **O(1)** | Dictionary lookup and known-node list operations. |
| `Put` (existing) | **O(1)** | Dictionary lookup, tuple update, known-node move. |
| `Put` (new) | **O(1)** | Dictionary lookup, optional tail eviction, head insertion. |
| Space | **O(C)** | At most `C` dictionary entries and `C` list nodes. |

Dictionary operations are **average-case** O(1), not a strict worst-case guarantee. Linked-list node moves are O(1) because we already have a node reference.

## Interview takeaways and edge cases

- **Capacity 1:** Every new distinct key evicts the previous key.
- **Missing `Get`:** Returns `-1` and does not affect recency.
- **Repeated `Get`:** Keeps the accessed key at MRU.
- **Updating an existing key:** Changes the value and refreshes recency, without eviction.
- **Eviction:** Always remove the **tail** and delete the corresponding dictionary entry.
- **No duplicates:** The dictionary maps each key to one linked-list node.
- **Why store the key in each node?** The tail must tell us which dictionary entry to delete.
- **Optional micro-optimization:** Wrap the move in `if (list.First != node)` to skip remove/reinsert when the node is already MRU. This does not change asymptotic complexity.

**One-line interview answer:** Use a dictionary from key to doubly linked-list node, keep MRU at the head and LRU at the tail, move accessed or updated nodes to the head, and evict from the tail when full.
