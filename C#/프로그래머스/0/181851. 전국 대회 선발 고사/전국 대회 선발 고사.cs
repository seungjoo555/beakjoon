using System;
using System.Collections.Generic;

public class Solution {
    public int solution(int[] rank, bool[] attendance) {
        List<int> rank_at = new List<int>();
        for(int i = 0; i < attendance.Length; i++){
            if(attendance[i]){
                rank_at.Add(rank[i]);
            }
        }
        rank_at.Sort();
        int answer = (10000 * Array.IndexOf(rank, rank_at[0]))
            + (100 * Array.IndexOf(rank, rank_at[1])) 
            + Array.IndexOf(rank, rank_at[2]);
        return answer;
    }
}