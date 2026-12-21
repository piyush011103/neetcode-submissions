public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }
        int[] arr = new int[26];
        for(int i = 0; i < s.Length; i++){
            char ch = s[i];
            arr[ch - 'a']++;
        }
        for(int i = 0; i < t.Length; i++){
            char ch = t[i];
            arr[ch - 'a']--;
            if(arr[ch - 'a'] < 0){
                return false;
            }
        }
        return true;
    }
}
