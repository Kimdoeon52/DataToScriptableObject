using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace DataToScriptableObject.Editor
{
    public class CSVParser
    {
        public class CSVData
        {
            public List<string> Headers { get; set; }
            public List<Dictionary<string, string>> Rows { get; set; }
        }

        public static CSVData ParseCSV(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Debug.LogError($"CSV file not found: {filePath}");
                return null;
            }

            var csvData = new CSVData
            {
                Headers = new List<string>(),
                Rows = new List<Dictionary<string, string>>()
            };

            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length == 0)
            {
                Debug.LogError("CSV file is empty");
                return null;
            }

            // Parse headers
            csvData.Headers = ParseLine(lines[0]);

            // Parse data rows
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                var values = ParseLine(lines[i]);
                var row = new Dictionary<string, string>();

                for (int j = 0; j < csvData.Headers.Count && j < values.Count; j++)
                {
                    row[csvData.Headers[j]] = values[j];
                }

                csvData.Rows.Add(row);
            }

            return csvData;
        }

        private static List<string> ParseLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            string current = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current.Trim());
                    current = "";
                }
                else
                {
                    current += c;
                }
            }

            result.Add(current.Trim());
            return result;
        }
    }
}
