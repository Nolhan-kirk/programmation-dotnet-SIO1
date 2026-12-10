namespace ConsoleAppButin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal[] butin = { 10.50m, 12m, 16.25m, 8m, 14m, 18.75m };

            Console.WriteLine($"Butin maximal : {ButinMax(butin)} couronnes");
            Console.WriteLine($"Butin minimal : {ButinMin(butin)} couronnes");
            Console.WriteLine($"Moyenne du butin : {MoyenneButin(butin)} couronnes");
        }

        static decimal ButinMax(decimal[] tab)
        {
            decimal maximum = tab[0];

            foreach (decimal valeur in tab)
            {
                if (valeur > maximum)
                {
                    maximum = valeur;
                }
            }

            return maximum;
        }

        static decimal ButinMin(decimal[] tab)
        {
            decimal minimum = tab[0];

            foreach (decimal valeur in tab)
            {
                if (valeur < minimum)
                {
                    minimum = valeur;
                }
            }

            return minimum;
        }

        static decimal MoyenneButin(decimal[] tab)
        {
            decimal total = 0m;

            foreach (decimal valeur in tab)
            {
                total += valeur;
            }

            return total / tab.Length;
        }
    }
}
