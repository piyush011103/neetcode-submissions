class Solution {
    public int[] twoSum(int[] nums, int target) {
        Hashtable<Integer, Integer> hs = new Hashtable<>();
        int[] ans = new int[2];
        for(int i = 0; i < nums.length; i++){
            int curr = target - nums[i];
            if(hs.containsKey(curr)){
                ans[0] = hs.get(curr);
                ans[1] = i;
                break;
            }
            hs.put(nums[i], i);
        }
        return ans;
    }
}
