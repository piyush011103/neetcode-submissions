public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> anagrams = new Dictionary<string, List<string>>();
        foreach(string word in strs)
        {
            int[] freq = new int[26];
            foreach(char c in word)
            {
                freq[c-'a']++;
            }

            StringBuilder sb = new StringBuilder();
            foreach(int i in freq)
            {
                sb.Append('#');
                sb.Append(i);
            }

            string key = sb.ToString();
            if (!anagrams.ContainsKey(key))
            {
                anagrams.Add(key, new List<string>());
            }

            anagrams[key].Add(word);
        }return new List<List<string>>(anagrams.Values);
    }
}
