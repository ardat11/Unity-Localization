using System;
using System.Collections.Generic;
using System.IO;

namespace ardat11_Localization
{
    public static class SheetSync
    {
        public static void Save(string directory, string name, IList<string> languages,
            string fallback, IList<string> sheets, int expected)
        {
            if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
                || name.Contains("/") || name.Contains("\\"))
                throw new ArgumentException("Use a file name without a directory.");
            if (sheets.Count != expected) throw new InvalidOperationException("Incomplete download.");
            var table = new TranslationTable(languages, fallback, sheets);
            string path = Path.Combine(directory, name + ".txt");
            Directory.CreateDirectory(directory);
            string temp = path + "." + Guid.NewGuid().ToString("N") + "~";
            try
            {
                File.WriteAllText(temp, table.ToCsv());
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }
    }
}
