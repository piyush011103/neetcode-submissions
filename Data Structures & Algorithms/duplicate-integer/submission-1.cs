public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> map = new();
        foreach(int i in nums){
            if(map.Contains(i)){
                return true;
            }else{
                map.Add(i);
            }
        }return false;
    }
}