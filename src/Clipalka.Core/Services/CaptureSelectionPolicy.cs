namespace Clipalka.Core.Services;

public enum CapturePurpose
{
    ManualRecording,
    ReplayBuffer
}

public static class CaptureSelectionPolicy
{
    private static readonly HashSet<string> Games = new(StringComparer.OrdinalIgnoreCase)
    {
        "RobloxPlayerBeta", "RobloxPlayer", "Windows10Universal", "RocketLeague",
        "FortniteClient-Win64-Shipping", "cs2", "csgo", "dota2", "Hearthstone",
        "VALORANT-Win64-Shipping", "League of Legends", "Minecraft.Windows",
        "GTA5", "GTA5_Enhanced", "r5apex", "EscapeFromTarkov", "Overwatch", "RustClient"
    };

    public static bool IsKnownGameProcess(string processName) =>
        Games.Contains(processName) || processName.EndsWith("-Win64-Shipping", StringComparison.OrdinalIgnoreCase);

    public static bool IsGameWindow(string processName, string windowClass, Func<string?> executablePath)
    {
        if (processName.StartsWith("ExitLag", StringComparison.OrdinalIgnoreCase) ||
            processName.StartsWith("ChatGPT", StringComparison.OrdinalIgnoreCase) ||
            processName.StartsWith("Codex", StringComparison.OrdinalIgnoreCase) ||
            processName.Contains("Launcher", StringComparison.OrdinalIgnoreCase) ||
            processName.Contains("Overlay", StringComparison.OrdinalIgnoreCase) ||
            processName.Contains("Tracker", StringComparison.OrdinalIgnoreCase) ||
            windowClass.StartsWith("Chrome_WidgetWin", StringComparison.OrdinalIgnoreCase))
            return false;

        if (IsKnownGameProcess(processName) ||
            windowClass is "UnityWndClass" or "UnrealWindow" or "Valve001" or "SDL_app" or "SDL3_app" ||
            (processName.Equals("javaw", StringComparison.OrdinalIgnoreCase) && windowClass is "GLFW30" or "LWJGL"))
            return true;

        var path = executablePath();
        return path is not null && (path.Contains(@"\steamapps\common\", StringComparison.OrdinalIgnoreCase) ||
            path.Contains(@"\Epic Games\", StringComparison.OrdinalIgnoreCase) ||
            path.Contains(@"\XboxGames\", StringComparison.OrdinalIgnoreCase));
    }

    public static bool HasGameWindowSize(int width, int height) => width >= 320 && height >= 240;

    public static bool ShouldReplaceReplayTarget(
        bool currentIsApplication,
        bool currentIsAlive,
        bool candidateIsApplication,
        bool isSameWindow = false)
    {
        if (currentIsApplication)
        {
            return !currentIsAlive || (candidateIsApplication && !isSameWindow);
        }

        return candidateIsApplication;
    }
}
