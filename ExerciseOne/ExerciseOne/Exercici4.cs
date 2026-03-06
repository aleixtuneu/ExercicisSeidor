using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExercicisSeidor
{
    public class Exercici4
    {
        public static void Execute()
        {
            Console.WriteLine("EXERCICI 4: ");

            // Dades d'exemple
            string paragraph = "Un bon algoritme és essencial per a un bon rendiment, ja que un algoritme ben dissenyat sempre millora el rendiment.";
            string[] forbiddenWords = { "un", "bon", "algoritme" };

            // Validació
            if (string.IsNullOrWhiteSpace(paragraph))
            {
                Console.WriteLine("Error, el paràgraf no pot estar buit.");
            }
            else
            {
                string result = FindMostFrequentWord(paragraph, forbiddenWords);

                Console.WriteLine($"Paràgraf: {paragraph}");
                Console.WriteLine($"Prohibides: [{string.Join(", ", forbiddenWords)}]");

                if (!string.IsNullOrEmpty(result))
                {
                    Console.WriteLine($"Resultat: {result}");
                }
                else
                {
                    Console.WriteLine("Resultat: No s'ha trobat cap paraula vàlida.");
                }
            }

            Console.WriteLine("FI DE L'EXERCICI 4");
            Console.WriteLine();
        }

        private static string FindMostFrequentWord(string paragraph, string[] forbidden)
        {
            // Passar a minúscules i eliminar caràcters de puntuació
            string clean = Regex.Replace(paragraph.ToLower(), @"[^\w\s]", "");

            //Convertir a HashSet
            HashSet<string> forbiddenSet = new HashSet<string>(forbidden.Select(p => p.ToLower()));

            // Separar per paraules
            string[] words = clean.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Contar freqüències
            Dictionary<string, int> recount = new Dictionary<string, int>();
            string winner = string.Empty;
            int maxFrequency = 0;

            foreach (string word in words)
            {
                if (recount.ContainsKey(word))
                {
                    recount[word]++;
                }
                else
                {
                    recount[word] = 1;
                }

                // En cas d'empat, la primera que apareix
                if (recount[word] > maxFrequency)
                {
                    maxFrequency = recount[word];
                    winner = word;
                }
            }

            return winner;
        }
    }
}
