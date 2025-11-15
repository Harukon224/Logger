namespace Logger
{
    public class LogLevel
    {
        public static readonly LogLevel Trace = new LogLevel("Trace", 0);
        public static readonly LogLevel Debug = new LogLevel("Debug", 1);
        public static readonly LogLevel Info  = new LogLevel("Info" , 2);
        public static readonly LogLevel Warn  = new LogLevel("Warn" , 3);
        public static readonly LogLevel Error = new LogLevel("Error", 4);
        public static readonly LogLevel Fatal = new LogLevel("Fatal", 5);
        public static readonly LogLevel Off   = new LogLevel("Off"  , 6);

        public string Name    { get; private set; }
        public int    Ordinal { get; private set; }

        public LogLevel(string name, int ordinal)
        {
            Name    = name;
            Ordinal = ordinal;
        }
    }
}
