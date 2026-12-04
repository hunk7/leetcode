/* https://leetcode.com/problems/insert-delete-getrandom-o1/ | Leetcode #380 - Insert Delete GetRandom O(1) */

public class RandomizedSet {
    private List<int> nums = new();
    private Dictionary<int, int> map = new();
    private Random random = new();
    public bool Insert(int val) {
        if (map.ContainsKey(val))
            return false;       // already exists
        map[val] = nums.Count; // store index to Dictionary
        nums.Add(val);         // add value O(1)
        return true;
    }
    public bool Remove(int val) {
        if (!map.ContainsKey(val))
            return false;      // not found
        int idx = map[val];
        int last = nums[^1];

        nums[idx] = last;    // move last into removed spot
        map[last] = idx;     // update moved index

        nums.RemoveAt(nums.Count - 1); // remove last
        map.Remove(val);               // remove mapping

        return true;
    }
    public int GetRandom() {
        return nums[random.Next(nums.Count)]; // random value
    }
}


/*
380. Insert Delete GetRandom O(1)

Implement the RandomizedSet class:

RandomizedSet() Initializes the RandomizedSet object.
bool insert(int val) Inserts an item val into the set if not present. Returns true if the item was not present, false otherwise.
bool remove(int val) Removes an item val from the set if present. Returns true if the item was present, false otherwise.
int getRandom() Returns a random element from the current set of elements (it's guaranteed that at least one element exists when this method is called). Each element must have the same probability of being returned.
You must implement the functions of the class such that each function works in average O(1) time complexity.

Example 1:

Input
["RandomizedSet", "insert", "remove", "insert", "getRandom", "remove", "insert", "getRandom"]
[[], [1], [2], [2], [], [1], [2], []]
Output
[null, true, false, true, 2, true, false, 2]

Explanation
RandomizedSet randomizedSet = new RandomizedSet();
randomizedSet.insert(1); // Inserts 1 to the set. Returns true as 1 was inserted successfully.
randomizedSet.remove(2); // Returns false as 2 does not exist in the set.
randomizedSet.insert(2); // Inserts 2 to the set, returns true. Set now contains [1,2].
randomizedSet.getRandom(); // getRandom() should return either 1 or 2 randomly.
randomizedSet.remove(1); // Removes 1 from the set, returns true. Set now contains [2].
randomizedSet.insert(2); // 2 was already in the set, so return false.
randomizedSet.getRandom(); // Since 2 is the only number in the set, getRandom() will always return 2.

Constraints:

-231 <= val <= 231 - 1
At most 2 * 105 calls will be made to insert, remove, and getRandom.
There will be at least one element in the data structure when getRandom is called.

Dry Run ~

Dry Run
Insert(10)

nums = [10]
map  = {10:0}

Insert(20)

nums = [10, 20]
map  = {10:0, 20:1}

Insert(30)

nums = [10, 20, 30]
map  = {10:0, 20:1, 30:2}

Remove(20)


Find:

idx = 1
last = 30


Move last element into removed spot:

nums[1] = 30

nums = [10, 30, 30]
map  = {10:0, 20:1, 30:1}


Remove last element and delete mapping of 20:

nums = [10, 30]
map  = {10:0, 30:1}

GetRandom()

index = random.Next(2);


Possible values:

index = 0 -> return 10
index = 1 -> return 30


Both have equal probability:

50% -> 10
50% -> 30

Removal Trick Visualization
Before:

Index: 0   1   2
       10  20  30

Remove 20

Swap with last:

Index: 0   1
       10  30


Key idea: Instead of deleting 20 and shifting everything left (O(n)), replace it with the last element and remove the last element (O(1)).

*/
