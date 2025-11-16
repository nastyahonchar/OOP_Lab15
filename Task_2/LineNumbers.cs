namespace LineNumbers
{
    using System;
    public class LineNumbers
    {
        static void Main()
        {
            string inputFilePath = "text.txt";
            string outputFilePath = "output.txt";

            ProcessLines(inputFilePath, outputFilePath);
        }

        public static void ProcessLines(string inputFilePath, string outputFilePath)
        {
            if (!File.Exists(inputFilePath))
            {
                Console.WriteLine("Error: input file not found.");
                return;
            }
            
            string[] lines = File.ReadAllLines(inputFilePath);
            List<string> result = new List<string>();

            int lineNumber = 1;

            foreach (var line in lines)
            {
                int letterCount = line.Count(char.IsLetter);
                int punctuationCount = line.Count(char.IsPunctuation);

                string formattedLine = $"Line {lineNumber}: {line} ({letterCount})({punctuationCount})";
                result.Add(formattedLine);

                lineNumber++;
            }

            File.WriteAllLines(outputFilePath, result);
        }
    }
}
