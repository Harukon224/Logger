using System;
using System.Text.RegularExpressions;

namespace Logger
{
    public static class TemplateRenderer
    {
        public static string ReplaceDateTime(this string input)
        {
            var output = Regex.Replace(input, @"\{datetime:(.*?)\}", match =>
            {
                var format = match.Groups[1].Value;
                return DateTime.Now.ToString(format);
            });
            return output;
        }

        public static string ReplaceLogLevel(this string input, LogLevel logLevel) => input.Replace("{loglevel}", logLevel.Name);

        public static string ReplaceMessage(this string input, string message) => input.Replace("{message}", message);
    }
}
