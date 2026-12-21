public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> map = new();
        PriorityQueue<int, int> pq = new();
        List<int> ans = new();

        foreach(int i in nums){
            if(map.ContainsKey(i)){
                map[i]++;
            }else{
                map.Add(i, 1);
            }
        }

        foreach(KeyValuePair<int, int> pair in map){
            pq.Enqueue(pair.Key, -pair.Value);
        }

        while(k > 0){
            ans.Add(pq.Dequeue());
            k--;
        }
        return ans.ToArray();
    }
}
