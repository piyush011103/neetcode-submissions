public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> map = new();
        int[] ans = new int[2];

        for(int i = 0; i < nums.Length; i++){
            int temp = target - nums[i];
            if(map.ContainsKey(temp)){
                ans = [Math.Min(i, map[temp]), Math.Max(i, map[temp])];
            }else{
                if(map.ContainsKey(nums[i])) continue;
                map.Add(nums[i], i);
            }
        }return ans;
    }
}
