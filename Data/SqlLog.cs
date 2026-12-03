using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DotNET10Goal.Data;

public class SqlLog : DbCommandInterceptor
{
    private readonly ILogger<SqlLog> _log;
    private readonly TimeSpan _limit;

    public SqlLog(ILogger<SqlLog> log, IConfiguration config)
    {
        _log = log;
        var ms = config.GetValue("Monitoring:SlowQueryMs", 200);
        _limit = TimeSpan.FromMilliseconds(ms);
    }

    public override DbDataReader ReaderExecuted(DbCommand command, CommandExecutedEventData eventData, DbDataReader result)
    {
        Check(command, eventData);
        return base.ReaderExecuted(command, eventData, result);
    }

    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        Check(command, eventData);
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }

    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        Check(command, eventData);
        return base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    private void Check(DbCommand command, CommandExecutedEventData eventData)
    {
        if (eventData.Duration <= _limit)
            return;

        _log.LogWarning("Slow sql ({Ms} ms): {Sql}", (int)eventData.Duration.TotalMilliseconds, command.CommandText);
    }
}
