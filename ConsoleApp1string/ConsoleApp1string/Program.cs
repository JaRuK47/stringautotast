namespace ConsoleApp1string
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string first, second;
            var simvolF = new HashSet<char>();
            var simvolS = new HashSet<char>();
            first = Console.ReadLine().ToLower();
            second = Console.ReadLine().ToLower();

            for (int i = 0; i < first.Length; i++)
            {
                simvolF.Add(first[i]);
            }
            for (int i = 0; i < second.Length; i++)
            {
                simvolS.Add(second[i]);
            }
            char[] array = simvolF.ToArray();
            for (int i = 0; i < simvolF.Count; i++)
            {
                var lenOld = simvolS.Count;
                simvolS.Add(array[i]);
                if (lenOld == simvolS.Count)
                {
                    Console.WriteLine("Да");
                }
                else
                {
                    Console.WriteLine("Нет");
                }
            }
        }
    }
}
