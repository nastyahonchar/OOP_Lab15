namespace EvenLines
{
    using System;
    public class EvenLines
    {
        static void Main()
        {
            string inputFilePath = "text.txt";

            Console.WriteLine(ProcessLines(inputFilePath));
        }

        public static string ProcessLines(string inputFilePath)
        {
            if (!File.Exists(inputFilePath))
            {
                return "Error: input file not found.";
            }

            string[] symbolsToReplace = { "-", ",", ".", "!", "?" };
            List<string> result = new List<string>();

            using (StreamReader reader = new StreamReader(inputFilePath))
            {
                int lineIndex = 0;

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine()!;

                    if (lineIndex % 2 == 0) 
                    {
                        foreach (var symbol in symbolsToReplace)
                        {
                            line = line.Replace(symbol, "@");
                        }

                        string[] words = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                        Array.Reverse(words);

                        result.Add(string.Join(" ", words));
                    }

                    lineIndex++;
                }
            }

            return string.Join(Environment.NewLine, result);
        }
    }
}
