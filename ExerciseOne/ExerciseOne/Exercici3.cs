using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicisSeidor
{
    public class Exercici3
    {
        public static void Execute()
        {
            Console.WriteLine("EXERCICI 3: ");

            // Dades d'exemple
            int[] numbers = { 3, 6, 11, 9 };
            int target = 9;

            int[] results = FindTwoSum(numbers, target);

            ShowResult(numbers, target, results);

            Console.WriteLine("FI DE L'EXERCICI 3");
            Console.WriteLine();
        }

        private static int[] FindTwoSum(int[] nums, int target)
        {
            // Validar dades d'entrada
            if (nums == null || nums.Length < 2)
            {
                return Array.Empty<int>();
            }

            Dictionary<int, int> visitats = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                // Si troba un número que sumat a l'actual dóna a l'objectiu
                if (visitats.ContainsKey(complement))
                {
                    return new int[] { visitats[complement], i };
                }

                // Si no, guardar el número actual i el seu índex
                visitats[nums[i]] = i;
            }

            // Si no es troba cap parella, retornar un array buit
            return Array.Empty<int>();
        }

        private static void ShowResult(int[] numbers, int target, int[] results)
        {
            Console.WriteLine($"Entrada: [{string.Join(", ", numbers)}], Objectiu: {target}");

            if (results.Length == 2)
            {
                Console.WriteLine($"Resultat: [{results[0]}, {results[1]}]");
            }
            else
            {
                Console.WriteLine("Resultat: No s'ha trobat cap parella que sumi el valor especificat.");
            }
        }
    }
}
