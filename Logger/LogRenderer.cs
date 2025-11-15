namespace Logger
{
    public class LogRenderer
    {
        public string LogFormat { get; }

        public LogRenderer(string logFormat)
        {
            LogFormat = logFormat;
        }

        public void Trace(string message) => Render(LogLevel.Trace, message);

        public void Debug(string message) => Render(LogLevel.Debug, message);

        public void Info (string message) => Render(LogLevel.Info , message);

        public void Warn (string message) => Render(LogLevel.Warn , message);

        public void Error(string message) => Render(LogLevel.Error, message);

        public void Fatal(string message) => Render(LogLevel.Fatal, message);

        public string Render(LogLevel logLevel, string message)
        {
            return LogFormat
                .ReplaceDateTime()
                .ReplaceLogLevel(logLevel)
                .ReplaceMessage(message);
        }
    }
}
