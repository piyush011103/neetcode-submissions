public class Solution {
    public bool IsAnagram(string s, string t) {
        Dictionary<char, int> map = new();
        for(int i = 0; i < s.Length; i++){
            if(map.ContainsKey(s[i])){
                map[s[i]]++;
            }else{
                map.Add(s[i], 1);
            }
        }

        for(int j = 0; j < t.Length; j++){
            if(map.ContainsKey(t[j])){
                map[t[j]]--;
                if(map[t[j]] <= 0){
                    map.Remove(t[j]);
                }
            }else{
                return false;
            }
        }return map.Count > 0 ? false : true;
    }
}
