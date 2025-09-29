namespace KonsolowaEgzamin2025Czerwiec
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ile wygenerować losowan?");
            int liczbaLosowan = Convert.ToInt32(Console.ReadLine());

            int[,] zestaw = new int[liczbaLosowan, 6];

            Random random = new Random();
            for(int i = 0; i < liczbaLosowan; i++)
            {
                for(int j = 0; j < 6; j++)
                {
                    zestaw[i, j] = random.Next(1, 50);
                }
            }

            Console.WriteLine("Zestawy wylosowanych liczb:");
            for (int i = 0; i < liczbaLosowan; i++)
            {
                Console.WriteLine($"Losowanie {i+1}:");
                for (int j = 0; j < 6; j++)
                {
                    Console.WriteLine(zestaw[i, j]);
                }
            }
        }
    }
}
