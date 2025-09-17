using System;
using System.Collections.Generic;

namespace mssa_week11challenge2
{
    internal class Program
    {
        // Returns the maximum number of instances of "balloon" that can be formed from text
        public static int MaxNumberOfBalloons(string text)
        {
            var freq = new Dictionary<char, int>();
            foreach (char c in text)
            {
                if (!freq.ContainsKey(c)) freq[c] = 0;
                freq[c]++;
            }
            int b = freq.ContainsKey('b') ? freq['b'] : 0;
            int a = freq.ContainsKey('a') ? freq['a'] : 0;
            int l = freq.ContainsKey('l') ? freq['l'] : 0;
            int o = freq.ContainsKey('o') ? freq['o'] : 0;
            int n = freq.ContainsKey('n') ? freq['n'] : 0;
            return Math.Min(b, Math.Min(a, Math.Min(l / 2, Math.Min(o / 2, n))));
        }

        static void Main(string[] args)
        {
            // Example usage
            Console.WriteLine(MaxNumberOfBalloons("nlaebolko")); // Output: 1
            Console.WriteLine(MaxNumberOfBalloons("loonbalxballpoon")); // Output: 2
            Console.WriteLine(MaxNumberOfBalloons("leetcode")); // Output: 0
        }
    }
}
