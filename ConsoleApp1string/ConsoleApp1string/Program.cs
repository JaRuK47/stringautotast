using System.Collections.Generic;

namespace ConsoleApp1string
{
    public class Logic
    {
        public static List<string> Result(HashSet<char> simvolF, HashSet<char> simvolS, string first, string second)
        {
            for (int i = 0; i < first.Length; i++)
            {
                simvolF.Add(first[i]);
            }
            for (int i = 0; i < second.Length; i++)
            {
                simvolS.Add(second[i]);
            }

            List<string> results = new List<string>();

            foreach (char c in simvolF)
            {
                if (simvolS.Contains(c))
                {
                    results.Add("да");
                }
                else
                {
                    results.Add("нет");
                }
            }
            return results;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            string first, second;
            var simvolF = new HashSet<char>();
            var simvolS = new HashSet<char>();

            first = Console.ReadLine().ToLower();
            second = Console.ReadLine().ToLower();

            List<string>  results = Logic.Result(simvolF, simvolS, first, second);

            Console.WriteLine(string.Join(" ", results));
        }
    }
}
