namespace HW_02_12_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(",").ToArray();
            foreach (string name in input)
            {

                if (name.Length >= 3 && name.Length < 16 && char.IsLetter(name, 0) && !name.Contains(" "))
                {

                    Console.WriteLine(name);

                }

            }
        }
    }
}
