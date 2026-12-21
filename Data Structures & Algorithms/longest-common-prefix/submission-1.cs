public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string subStr = strs[0];
        string ans = "";
        int n = 0;
        while(subStr.Length > 0 && n < strs.Length){
            if(strs[n].StartsWith(subStr)){
                n++;
            }else{
                subStr = subStr[..^1];
                if(subStr.Length == 0) return "";
            }
        }
        return subStr;
    }
}