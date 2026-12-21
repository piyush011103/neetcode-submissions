public class Solution {
    public bool hasDuplicate(int[] nums) {
        Dictionary<int, int> uniqueNums = new Dictionary<int, int>();
        foreach(var num in nums){
            if(uniqueNums.ContainsKey(num)){
                return true;
            }
            uniqueNums.Add(num, 1);
        }
        return false;
    }
}