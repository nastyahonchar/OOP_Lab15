namespace DirectoryTraversal
{
    using System;
    public class DirectoryTraversal
    {
        static void Main()
        {
            string path = Console.ReadLine();
            string reportFileName = "report.txt";

            string reportContent = TraverseDirectory(path);
            Console.WriteLine(reportContent);

            WriteReportToDesktop(reportContent, reportFileName);
        }

        public static string TraverseDirectory(string inputFolderPath)
        {
            if (!Directory.Exists(inputFolderPath))
                return "Error: path doesn't exist.";

            string[] allFiles = Directory.GetFiles(inputFolderPath);

            var filesByExtension = new Dictionary<string, List<FileInfo>>();

            foreach (var filePath in allFiles)
            {
                var fileInfo = new FileInfo(filePath);
                string ext = fileInfo.Extension.ToLower();

                if (!filesByExtension.ContainsKey(ext))
                    filesByExtension[ext] = new List<FileInfo>();

                filesByExtension[ext].Add(fileInfo);
            }

            var sortedExtensions = filesByExtension.OrderByDescending(kvp => kvp.Value.Count).ThenBy(kvp => kvp.Key);

            var reportLines = new List<string>();

            foreach (var extGroup in sortedExtensions)
            {
                string ext = extGroup.Key;
                var files = extGroup.Value.OrderBy(f => f.Length).ToList();

                reportLines.Add($"{ext}");
                foreach (var f in files)
                {
                    double sizeKb = f.Length / 1024.0;
                    reportLines.Add($"--{f.Name} - {sizeKb:F3}kb");
                }
            }

            return string.Join(Environment.NewLine, reportLines);
        }

        public static void WriteReportToDesktop(string textContent, string reportFileName)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string fullPath = Path.Combine(desktopPath, reportFileName);

            File.WriteAllText(fullPath, textContent);
        }
    }
}
