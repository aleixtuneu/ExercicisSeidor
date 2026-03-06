using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicisSeidor
{
    public class Exercici5
    {
        public static void Execute()
        {
            Console.WriteLine("EXERCICI 5: ");

            // Dades d'exemple
            int[] prices = { 8, 1, 5, 3, 6, 4 };

            // Validar
            if (prices == null || prices.Length < 2)
            {
                Console.WriteLine("Error: Es necessiten almenys dos dies de preus per calcular un benefici.");
            }
            else
            {
                int maxBenefit = CalculateMaxBenefit(prices);

                Console.WriteLine($"Preus per dia: [{string.Join(", ", prices)}]");

                if (maxBenefit > 0)
                {
                    Console.WriteLine($"REsultat: {maxBenefit}");
                }
                else
                {
                    Console.WriteLine($"Resultat: 0 (No és possible obtenir cap benefici)");
                }
            }

            Console.WriteLine("FI DE L'EXERCICI 5");
            Console.WriteLine();
        }

        private static int CalculateMaxBenefit(int[] prices)
        {
            int maxBenefit = 0;
            int minimumPrice = int.MaxValue; // Començar amb el valor més alt possible

            foreach (int actualPrice in prices)
            {
                // Actualitzar el preu mínim trobat
                if (actualPrice < minimumPrice)
                {
                    minimumPrice = actualPrice;
                }

                // Calcular benefici si venguéssim avui havent comprat el dia més barat anterior
                int benefitToday = actualPrice - minimumPrice;

                // Si el benefici d'avui és millor que el que teníem, l'actualitzem
                if (benefitToday > maxBenefit)
                {
                    maxBenefit = benefitToday;
                }
            }

            return maxBenefit;
        }
    }
}
