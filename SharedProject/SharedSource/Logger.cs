using Barotrauma;
using Barotrauma.Debugging;
using Barotrauma.Networking;
using Barotrauma.Plugins;
using Microsoft.Xna.Framework;

namespace NonHumanRaces;
public sealed class DebugLogger {
    private const string LOG_PREFIX = "NHR";
    private const string MASTER_LOG_PREFIX = "__MASTERLOG__";
    private const string PLATFORM_PREFIX =
    #if CLIENT
    "CL"
    #elif SERVER
    "SV"
    #else
    "??"
    #endif
    ;

    static Dictionary<string, DebugLogger> _loggerCache = [];

    internal static DebugLogger Get(string prefix) {
        if(!_loggerCache.TryGetValue(prefix ??= MASTER_LOG_PREFIX, out var retLog)) {
            retLog = new DebugLogger(prefix);
            _loggerCache.Add(prefix, retLog);
        }

        return retLog;
    }
    public readonly string Prefix;
    public Color InfoColor { get; internal set; } = Color.Purple;
    public Color NoticeColor { get; internal set; } = Color.MediumPurple;
    public Color WarningColor { get; internal set; } = Color.Yellow;
    public Color ErrorColor { get; internal set; } = Color.IndianRed;

    // private static IDebugConsole debugConsole => PluginServiceProvider.GetService<IDebugConsole>();

    private DebugLogger(string prefix) {
        if(prefix == MASTER_LOG_PREFIX) {
            prefix = "";
        }

        Prefix = $"[{$"{LOG_PREFIX} {prefix}".TrimEnd()}] [{PLATFORM_PREFIX}]";
    }

    private void SendConsoleMessage(Color color, params object[] values) {
        var message = string.Join(' ', [..values]);
        var fullMessage = string.Join(' ', Prefix, message);
        DebugConsoleCore.NewMessage(fullMessage, color);

        #if SERVER
        if(GameMain.Server == null) {
            return;
        }
        ChatMessage consoleMessage = ChatMessage.Create("", fullMessage, ChatMessageType.Console, null, textColor: color);
        ChatMessage logMessage = ChatMessage.Create(Prefix, message, ChatMessageType.ServerLog, null, textColor: color);
        foreach(var client in GameMain.Server.ConnectedClients) {
            GameMain.Server.SendDirectChatMessage(consoleMessage, client);
            if(GameMain.Server.ServerSettings.SaveServerLogs && client.HasPermission(ClientPermissions.ServerLog)) {
                GameMain.Server.SendDirectChatMessage(logMessage, client);
            }
        }
        #endif
    } 

    public void Custom(Color color, params object[] values) {
        SendConsoleMessage(color, values);
    }

    public void Log(params object[] values) => SendConsoleMessage(InfoColor, values);
    public void Notice(params object[] values) => SendConsoleMessage(NoticeColor, values);
    public void Warn(params object[] values) => SendConsoleMessage(WarningColor, values);
    public void Error(params object[] values) => SendConsoleMessage(ErrorColor, values);
}