using BepInEx.Logging;
using BetterAmongUs.Utilities;

namespace BetterAmongUs.Modules;

internal sealed class BAULogger(ManualLogSource manualLogSource)
{
    private readonly ManualLogSource _manualLogSource = manualLogSource;

    internal void Log(string info, string tag = "Log", bool hostOnly = false)
    {
        if (hostOnly && !GameState.IsHost)
            return;

        _manualLogSource.LogInfo($"[{tag}] {info}");
    }

    internal void LogHeader(string info, string tag = "LogHeader", bool hostOnly = false)
    {
        Log($"-------------- {info} --------------", tag, hostOnly);
    }

    internal void LogCheat(string info, string tag = "AntiCheat", bool hostOnly = false)
    {
        Log(info, tag, hostOnly);
    }

    internal void Warning(string info, string tag = "Warning", bool hostOnly = false)
    {
        if (hostOnly && !GameState.IsHost)
            return;

        _manualLogSource.LogWarning($"[{tag}] {info}");
    }

    internal void Error(string info, string tag = "Error", bool hostOnly = false)
    {
        if (hostOnly && !GameState.IsHost)
            return;

        _manualLogSource.LogError($"[{tag}] {info}");
    }

    internal void Error(Exception ex, string tag = "Error", bool hostOnly = false)
    {
        Error(ex.ToString(), tag, hostOnly);
    }

    internal void Test()
    {
        Log("------------------> TEST <------------------", "TEST");
        InGame("TEST");
    }

    internal void InGame(string info, bool hostOnly = false)
    {
        if (hostOnly && !GameState.IsHost)
            return;

        if (HudManager.InstanceExists)
            HudManager.Instance.Notifier.AddDisconnectMessage(info);

        Log(info, "InGame", hostOnly);
    }

    internal void LogPrivate(string info, string tag = "Log", bool hostOnly = false)
    {
        if (hostOnly && !GameState.IsHost)
            return;

        try
        {
            string encrypted = Encryptor.Encrypt(info);

            _manualLogSource.LogInfo(
                $"[{tag}] {BAUPlugin.Constants.ENCRYPTED_LOG_PREFIX}" +
                $"{encrypted}" +
                $"{BAUPlugin.Constants.ENCRYPTED_LOG_POSTFIX}");
        }
        catch (Exception ex)
        {
            Error(ex, "LogPrivate");
        }
    }

    internal static string DecryptLogs(string logText)
    {
        string newLog = string.Empty;
        string[] logArray = logText.Split(
            [Environment.NewLine],
            StringSplitOptions.None);

        foreach (string text in logArray)
        {
            if (text.Contains(BAUPlugin.Constants.ENCRYPTED_LOG_PREFIX) &&
                text.Contains(BAUPlugin.Constants.ENCRYPTED_LOG_POSTFIX))
            {
                int start = text.IndexOf(BAUPlugin.Constants.ENCRYPTED_LOG_PREFIX);
                int end = text.IndexOf(BAUPlugin.Constants.ENCRYPTED_LOG_POSTFIX);

                string before = text[..start];
                string encrypted = text.Substring(start + 1, end - start - 1);
                string after = text[(end + 1)..];

                try
                {
                    string decrypted = Encryptor.Decrypt(encrypted);
                    newLog += before + decrypted + after + "\n";
                }
                catch
                {
                    newLog += text + "\n";
                }
            }
            else
            {
                newLog += text + "\n";
            }
        }

        return newLog;
    }
}