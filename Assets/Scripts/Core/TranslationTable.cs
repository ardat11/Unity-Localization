using System;
using System.Collections.Generic;
using System.Text;

namespace ardat11_Localization
{
    public sealed class TranslationTable
    {
        private readonly Dictionary<string, string[]> entries = new Dictionary<string, string[]>();
        private readonly Dictionary<string, int> columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly string[] codes;
        private readonly int fallback;

        public TranslationTable(IList<string> languages, string defaultLanguage, IEnumerable<string> sheets)
        {
            if (languages == null || languages.Count == 0) throw new FormatException("Configure language codes.");
            codes = new string[languages.Count];
            for (int i = 0; i < codes.Length; i++)
            {
                string code = languages[i]?.Trim();
                if (string.IsNullOrEmpty(code) || columns.ContainsKey(code))
                    throw new FormatException("Language codes must be unique and non-empty.");
                codes[i] = code;
                columns.Add(code, i);
            }
            if (!columns.TryGetValue(defaultLanguage?.Trim() ?? "", out fallback))
                throw new FormatException("Default language is missing from language codes.");

            int number = 0;
            foreach (string sheet in sheets)
            {
                number++;
                try { AddSheet(sheet, number == 1); }
                catch (FormatException e) { throw new FormatException($"Sheet {number}: {e.Message}", e); }
            }
            if (number == 0) throw new FormatException("No sheets configured.");
        }

        private void AddSheet(string sheet, bool first)
        {
            int[] map = null;
            int before = entries.Count;
            foreach (var row in Csv.Read(sheet))
            {
                if (map == null)
                {
                    map = MapHeader(row, first);
                    continue;
                }
                string key = row[0].Trim();
                if (key.Length == 0 || row.Length < 2 || row.Length > codes.Length + 1)
                    throw new FormatException($"Invalid translation row for '{key}'.");
                if (entries.ContainsKey(key)) throw new FormatException($"Duplicate key '{key}'.");
                var values = new string[codes.Length];
                for (int i = 1; i < row.Length; i++) values[map[i - 1]] = row[i];
                entries.Add(key, values);
            }
            if (before == entries.Count) throw new FormatException("Sheet has no translations.");
        }

        private int[] MapHeader(string[] header, bool first)
        {
            if (header.Length != codes.Length + 1 || !header[0].Trim().Equals("Key", StringComparison.OrdinalIgnoreCase))
                throw new FormatException("Expected Key and one column per language.");

            var map = new int[codes.Length];
            var used = new HashSet<int>();
            // Older sheets use display names in the configured order on the first tab.
            bool legacy = first && Array.TrueForAll(header[1..], h => !columns.ContainsKey(h.Trim()));
            for (int i = 0; i < map.Length; i++)
            {
                string name = header[i + 1].Trim();
                if (legacy && name.Length > 0 && !columns.ContainsKey(name)) columns.Add(name, i);
                if (!columns.TryGetValue(name, out map[i]) || !used.Add(map[i]))
                    throw new FormatException($"Unknown or duplicate column '{name}'.");
            }
            return map;
        }

        private int ResolveColumn(string language) =>
            language != null && columns.TryGetValue(language.Trim(), out int index) ? index : fallback;

        public string ResolveLanguage(string language) => codes[ResolveColumn(language)];

        public string Localize(string key, string language)
        {
            if (key != null && entries.TryGetValue(key, out var values))
            {
                int index = ResolveColumn(language);
                if (!string.IsNullOrWhiteSpace(values[index])) return values[index];
                if (!string.IsNullOrWhiteSpace(values[fallback])) return values[fallback];
            }
            return $"MISSING_{key}";
        }

        public string ToCsv()
        {
            var output = new StringBuilder("Key");
            foreach (string code in codes) output.Append(',').Append(Csv.Escape(code));
            foreach (var pair in entries)
            {
                output.Append('\n').Append(Csv.Escape(pair.Key));
                foreach (string value in pair.Value) output.Append(',').Append(Csv.Escape(value));
            }
            return output.ToString();
        }
    }
}
