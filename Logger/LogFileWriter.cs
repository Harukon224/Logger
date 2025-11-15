using System;
using System.IO;

namespace Logger
{
    public class LogFileWriter
    {
        private bool _useNewLogFiles = false;

        public LogRenderer LogRenderer    { get; private set; }

        public string      FilePathFormat { get; private set; }

        public string      SavingFilePath { get; private set; } = string.Empty;

        public LogFileWriter(LogRenderer logRenderer, string filePathFormat)
        {
            LogRenderer    = logRenderer;
            FilePathFormat = filePathFormat;
        }

        public LogFileWriter(string logFormat, string filePathFormat)
        {
            LogRenderer    = new LogRenderer(logFormat);
            FilePathFormat = filePathFormat;
        }

        public void UseNewLogFiles() => _useNewLogFiles = true;

        public void Trace(string message) => WriteLog(LogLevel.Trace, message);

        public void Debug(string message) => WriteLog(LogLevel.Debug, message);

        public void Info (string message) => WriteLog(LogLevel.Info , message);

        public void Warn (string message) => WriteLog(LogLevel.Warn , message);

        public void Error(string message) => WriteLog(LogLevel.Error, message);

        public void Fatal(string message) => WriteLog(LogLevel.Fatal, message);

        public void WriteLog(LogLevel logLevel, string message)
        {
            if (_useNewLogFiles || SavingFilePath == string.Empty)
            {
                SavingFilePath = FilePathFormat.ReplaceDateTime();
            }
            _useNewLogFiles = false;

            var directoryPath = Path.GetDirectoryName(SavingFilePath);
            if (!Directory.Exists(directoryPath) && !string.IsNullOrEmpty(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var renderedLog = LogRenderer.Render(logLevel, message);

            File.AppendAllText(SavingFilePath, $"{renderedLog}{Environment.NewLine}");
        }
    }
}
