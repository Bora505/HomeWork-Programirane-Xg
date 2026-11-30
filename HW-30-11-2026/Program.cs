using System.Text;

namespace HW_30_11_2026
{
    internal class Program
    {
        static void Main(string[] args)
        { // 1.
            string word = Console.ReadLine();
            int n = int.Parse(Console.ReadLine());

            string result = "";

            for (int i = 0; i < n; i++)
            {
                if (i > 0)
                {
                    result += " - ";
                }

                result += word;
            }

            Console.WriteLine(result);
            //2.
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 1; i <= n; i++)
            {
                if (i == 1)
                {
                    stringBuilder.Append(word);
                }
                else
                {
                    stringBuilder.Append(" - " + word);
                }
            }
            Console.WriteLine(stringBuilder.ToString());
        } 
    }
}
