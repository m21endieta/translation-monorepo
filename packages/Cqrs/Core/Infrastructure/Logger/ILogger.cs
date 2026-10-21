namespace BackendMonorepo.Cqrs.Core.Infrastructure.Logger;

public interface ILogger
{
    void InformationLog(string message, params object[] args);
    void ErrorLog(string message, params object[] args);
}
