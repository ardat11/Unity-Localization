using System;
using System.Collections.Generic;
using System.Text;

namespace ardat11_Localization
{
    internal static class Csv
    {
        public static IEnumerable<string[]> Read(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Empty sheet.");
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false, closed = false;
            for (int i = text[0] == '\uFEFF' ? 1 : 0; i <= text.Length; i++)
            {
                char c = i == text.Length ? '\n' : text[i];
                if (quoted)
                {
                    if (c != '"') field.Append(c);
                    else if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = false;
                        closed = true;
                    }
                    continue;
                }

                if (c == ',' || c == '\r' || c == '\n')
                {
                    row.Add(field.ToString());
                    field.Clear();
                    closed = false;
                    if (c == ',') continue;
                    if (row.Count > 1 || !string.IsNullOrWhiteSpace(row[0]))
                        yield return row.ToArray();
                    row.Clear();
                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                }
                else if (closed) throw new FormatException("Unexpected text after closing quote.");
                else if (c == '"' && field.Length == 0) quoted = true;
                else if (c == '"') throw new FormatException("Unexpected quote in field.");
                else field.Append(c);
            }
            if (quoted) throw new FormatException("Unclosed quoted field.");
        }

        public static string Escape(string value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
    }
}
