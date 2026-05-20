using BepInEx.Logging;

namespace TimelineMod;

public static class LogManager
{
    private static ManualLogSource _logger;

    public static void Initialize(ManualLogSource l)
    {
        _logger = l;
    }
    
    public static ManualLogSource Logger => _logger;
    
    #region Functions

    public static void Info(string m, string type = null) => _logger.LogInfo(type != null ? $"[{type}] " : "" + m);
    public static void Error(string m, string type = null) => _logger.LogError(type != null ? $"[{type}] " : "" + m);
    public static void Warning(string m, string type = null) => _logger.LogWarning(type != null ? $"[{type}] " : "" + m);
    public static void Debug(string m, string type = null) => _logger.LogDebug(type != null ? $"[{type}] " : "" + m);

    #endregion
}