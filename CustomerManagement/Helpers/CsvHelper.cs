using System.Text;

namespace CustomerManagement.Helpers
{
    public static class CsvHelper
    {
        public static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            // Check if field needs escaping
            bool needsEscaping = field.Contains(",") ||
                                 field.Contains("\"") ||
                                 field.Contains("\n") ||
                                 field.Contains("\r");

            if (needsEscaping)
            {
                // Escape double quotes by doubling them
                string escaped = field.Replace("\"", "\"\"");
                return $"\"{escaped}\"";
            }

            return field;
        }

        public static string FormatDateForCsv(DateTime date)
        {
            return date.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}