public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length) return false;
        var resultS = s.OrderBy(s => s);
        var resultT = t.OrderBy(t => t);
        return resultS.SequenceEqual(resultT);
    }
}
