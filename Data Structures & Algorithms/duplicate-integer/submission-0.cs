public class Solution {
    public bool hasDuplicate(int[] nums) {
        var isDuplicate = nums.Length != nums.Distinct().Count();
        return isDuplicate;
    }
}