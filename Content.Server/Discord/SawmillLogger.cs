using NetCord.Logging;
using NLogLevel = NetCord.Logging.LogLevel;
using LogLevel = Robust.Shared.Log.LogLevel;

namespace Content.Server.Discord;

public sealed class SawmillLogger(ISawmill sawmill) : IGatewayLogger, IRestLogger, IVoiceLogger
{
    private static LogLevel GetLogLevel(NLogLevel logLevel)
    {
        return logLevel switch
        {
            NLogLevel.Critical => LogLevel.Fatal,
            NLogLevel.Error => LogLevel.Error,
            NLogLevel.Warning => LogLevel.Warning,
            _ => LogLevel.Debug,
        };
    }

    public void Log<TState>(NLogLevel logLevel, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        sawmill.Log(GetLogLevel(logLevel), exception, formatter(state, exception));
    }

    public bool IsEnabled(NLogLevel level) => true;
}
