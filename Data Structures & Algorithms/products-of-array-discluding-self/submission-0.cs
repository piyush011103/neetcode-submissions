public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int[] prefix = new int[nums.Length];
        int[] suffix = new int[nums.Length];
        int[] ans = new int[nums.Length];
        int temp = 1;
        for(int i = 0; i < nums.Length; i++){
            if(i == 0){
                prefix[i] = temp;
                continue;
            }
            temp *= nums[i - 1];
            prefix[i] = temp;
        }

        temp = 1;
        for(int j = nums.Length - 1; j >= 0; j--){
            if(j == nums.Length - 1){
                suffix[j] = temp;
                continue;
            }
            temp *= nums[j + 1];
            suffix[j] = temp;
        }

        for(int k = 0; k < nums.Length; k++){
            ans[k] = prefix[k] * suffix[k];
        }
        return ans;
    }
}
