using ILogger = BackendMonorepo.Cqrs.Core.Infrastructure.Logger.ILogger;
using System.Globalization;

namespace BackendMonorepo.Translations.src.Infrastructure.Logger;

public sealed class ConsoleLogger : ILogger
{
    public void InformationLog(string message, params object[] args) =>
        Console.WriteLine($"[INFO]  {Format(message, args)}");

    public void ErrorLog(string message, params object[] args) =>
        Console.WriteLine($"[ERROR] {Format(message, args)}");

    private static string Format(string message, object[] args)
    {
        return (args == null || args.Length == 0)
            ? message
            : string.Format(CultureInfo.InvariantCulture, message, args);
    }
}
