/* Exercici 2
Donat un string. Retorna l’índex del primer caràcter que només apareix una vegada. -1 en cas que no
existeixi.
Exemple
Entrada: “repertori”
Resultat: 2 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ExercicisSeidor
{
    public class Exercici2
    {
        public static void Execute()
        {
            Console.WriteLine("EXERCICI 2: ");

            // Paraules d'exemple
            string[] testInputs = { "repertori", "llitera", "aabbcc" };

            foreach (var input in testInputs)
            {
                int index = FindFirstUniqueCharIndex(input);

                // Mostrar resultat
                string resultText = (index != -1) ? $"L'índex és: {index} (caràcter '{input[index]}')" : "No hi ha caràcters únics (-1)";

                Console.WriteLine($"Entrada: {input}");
            }

            Console.WriteLine("FI DE L'EXERCICI 2");
            Console.WriteLine();
        }

        private static int FindFirstUniqueCharIndex(string text)
        {
            // Si l'string és buit retornar -1
            if (string.IsNullOrEmpty(text))
            {
                return -1;
            }

            // Contar freqüències de cada caràcter
            Dictionary<char, int> charCounts = new Dictionary<char, int>();

            foreach (char c in text)
            {
                if (charCounts.ContainsKey(c))
                {
                    charCounts[c]++;
                }
                else
                {
                    charCounts[c] = 1;
                }
            }

            // Buscar el primer caràcter que tingu un comptador d'1
            for (int i = 0; i < text.Length; i++)
            {
                if (charCounts[text[i]] == 1)
                {
                    return i; // retornar índex del primer únic 
                }
            }

            // Si s'arriba aqui, cap caràcter és únic
            return -1;
        }
    }
}
