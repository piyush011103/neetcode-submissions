public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        if (strs == null || strs.Length == 0) return "";
        
        string prefix = strs[0];
        
        for (int i = 1; i < strs.Length; i++) {
            // Keep slicing the prefix until strs[i] starts with it
            while (!strs[i].StartsWith(prefix)) {
                prefix = prefix[..^1]; // Removes the last character
                if (prefix.Length == 0) return "";
            }
        }
        
        return prefix;
    }
}
