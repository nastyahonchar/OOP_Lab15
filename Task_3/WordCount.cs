namespace WordCount
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class WordCount
    {
        static void Main()
        {
            string wordsPath = "words.txt";
            string textPath = "text.txt";

            string actualResultsPath = "actualResults.txt";
            string sortedResultsPath = "sortedResults.txt";

            ProcessWords(wordsPath, textPath, actualResultsPath, sortedResultsPath);
        }

        public static void ProcessWords(string wordsFilePath, string textFilePath, string actualOutputPath, string sortedOutputPath)
        {
            if (!File.Exists(wordsFilePath))
            {
                Console.WriteLine($"Error: file '{wordsFilePath}' not found.");
                return;
            }

            if (!File.Exists(textFilePath))
            {
                Console.WriteLine($"Error: file '{textFilePath}' not found.");
                return;
            }
            
            string[] words = File.ReadAllLines(wordsFilePath).Select(w => w.ToLower()).ToArray();

            string text = File.ReadAllText(textFilePath).ToLower();

            Dictionary<string, int> wordCounts = new Dictionary<string, int>();

            foreach (string word in words)
            {
                int count = CountOccurrences(text, word);
                wordCounts[word] = count;
            }

            File.WriteAllLines(actualOutputPath, wordCounts.Select(kvp => $"{kvp.Key} - {kvp.Value}"));

            var sorted = wordCounts.OrderByDescending(kvp => kvp.Value).ThenBy(kvp => kvp.Key).ToList();

            File.WriteAllLines(sortedOutputPath, sorted.Select(kvp => $"{kvp.Key} - {kvp.Value}"));
        }

        private static int CountOccurrences(string text, string word)
        {
            char[] separators = { ' ', '\n', '\r', '\t', ',', '.', '!', '?', '-', ';', ':' };
            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            
            return words.Count(w => w == word);
        }
    }
}
