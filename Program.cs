using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class LogEntry
{
    public string Severity { get; private set; }
    public string Code { get; private set; }

    private static readonly Regex logPattern = new Regex(@"(ERROR|WARN):(\w+)", RegexOptions.IgnoreCase);

    public static LogEntry Parse(string logLine)
    {
        var match = logPattern.Match(logLine);
        if (!match.Success) return null;

        return new LogEntry
        {
            Severity = match.Groups[1].Value.ToUpper(),
            Code = match.Groups[2].Value.ToUpper()
        };
    }
}


namespace _15activity_log_analyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var logLines = new List<string>
        {
            "2025-08-14 10:00:00 ERROR:404 Page not found",
            "2025-08-14 10:01:00 warn:100 Disk space low",
            "2025-08-14 10:02:00 ERROR:500 Server error",
            "2025-08-14 10:03:00 error:404 Another missing page",
            "2025-08-14 10:04:00 INFO: Startup complete",
            "2025-08-14 10:05:00 WARN:200 Memory usage high",
            "2025-08-14 10:06:00 ERROR:500 Another server error",
            "2025-08-14 10:07:00 error:404 Missing page again"
        };

            int topK = 3;

            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int totalErrorWarn = 0;

            foreach (var line in logLines)
            {
                var entry = LogEntry.Parse(line);
                if (entry != null)
                {
                    string key = $"{entry.Severity}:{entry.Code}";
                    counts[key] = counts.ContainsKey(key) ? counts[key] + 1 : 1;
                    totalErrorWarn++;
                }
            }

            var sorted = counts.OrderByDescending(kv => kv.Value).Take(topK);

            Console.WriteLine($"Top {topK} Codes:");
            foreach (var kv in sorted)
            {
                double percentage = (kv.Value / (double)totalErrorWarn) * 100;
                Console.WriteLine($"{kv.Key} - {kv.Value} occurrences ({percentage:F2}%)");
            }
        }
    }
}




