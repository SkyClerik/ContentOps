using System.Runtime.CompilerServices;

namespace ContentOps.Contracts
{
    /// <summary>
    /// Высокопроизводительный компонент расширения для вывода логов в режиме отладки.
    /// Работает без рефлексии, без паттерн-матчинга и без циклических зависимостей.
    /// </summary>
    public static class LoggerExtensions
    {
        /// <summary>
        /// Выводит информационное сообщение (Cyan) с автоматическим определением имени файла.
        /// </summary>
        public static void LogInfo(this object caller, string message, bool logTime = true, [CallerFilePath] string callerPath = "")
        {
            WriteLog(message, ConsoleColor.Cyan, logTime, callerPath);
        }

        /// <summary>
        /// Выводит сообщение об успехе (Green) с автоматическим определением имени файла.
        /// </summary>
        public static void LogSuccess(this object caller, string message, bool logTime = true, [CallerFilePath] string callerPath = "")
        {
            WriteLog(message, ConsoleColor.Green, logTime, callerPath);
        }

        /// <summary>
        /// Выводит предупреждение (Yellow) с автоматическим определением имени файла.
        /// </summary>
        public static void LogWarning(this object caller, string message, bool logTime = true, [CallerFilePath] string callerPath = "")
        {
            WriteLog(message, ConsoleColor.Yellow, logTime, callerPath);
        }

        /// <summary>
        /// Выводит сообщение об ошибке (Red) с автоматическим определением имени файла.
        /// </summary>
        public static void LogError(this object caller, string message, bool logTime = true, [CallerFilePath] string callerPath = "")
        {
            WriteLog(message, ConsoleColor.Red, logTime, callerPath);
        }

        /// <summary>
        /// Быстрый внутренний метод вывода лога.
        /// </summary>
        private static void WriteLog(string message, ConsoleColor color, bool logTime, string callerPath)
        {
#if DEBUG
            string senderName = string.IsNullOrEmpty(callerPath) ? "CoreSystem" : Path.GetFileNameWithoutExtension(callerPath);

            string timeStamp = logTime ? $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " : string.Empty;

            ConsoleColor previousColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine($"{timeStamp}[{senderName}] {message}");
            Console.ForegroundColor = previousColor;
#endif
        }
    }
}
