using System.Diagnostics;
using System.Text;
using System.Runtime.InteropServices;
using Clipalka.Core.Models;
using Clipalka.Core.Services;
using ScreenRecorderLib;

namespace Clipalka.App.Services;

public sealed record CaptureTarget(
    RecordingSourceBase Source,
    string Name,
    bool IsApplication,
    nint WindowHandle = default,
    uint ProcessId = 0)
{
    public bool SameSource(CaptureTarget other) =>
        IsApplication ? other.IsApplication && WindowHandle == other.WindowHandle && ProcessId == other.ProcessId :
        Source is DisplayRecordingSource display && other.Source is DisplayRecordingSource next &&
        display.DeviceName == next.DeviceName;
}

public sealed class CaptureTargetService
{
    private static readonly HashSet<string> NonCaptureProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "clipalka", "explorer", "searchhost", "shellexperiencehost", "startmenuexperiencehost",
        "textinputhost", "applicationframehost", "systemsettings", "dwm", "lockapp",
        "chrome", "msedge", "firefox", "opera", "brave", "arc", "discord", "telegram", "spotify",
        "code", "devenv", "windowsterminal", "cmd", "powershell", "pwsh", "notepad",
        "steam", "steamwebhelper", "epicgameslauncher", "battle.net", "upc", "eadesktop",
        "gamenetwork", "chatgpt", "codex"
    };

    public CaptureTarget Resolve(AppSettings settings, CapturePurpose purpose, CaptureTarget? previous = null)
    {
        if (settings.AutoCaptureGame)
        {
            var foreground = GetForegroundWindow();
            if (previous is { IsApplication: true } && previous.WindowHandle == foreground && IsTargetAlive(previous))
                return previous;
            var game = FindGame(foreground);
            if (game is not null) return game;
            if (purpose == CapturePurpose.ReplayBuffer)
            {
                if (previous is { IsApplication: true } && IsTargetAlive(previous)) return previous;
                // The game can already be running behind another app when replay starts.
                EnumWindows((window, _) =>
                {
                    if (window != foreground) game = FindGame(window);
                    return game is null;
                }, 0);
                if (game is not null) return game;
            }
        }

        if (previous is { IsApplication: false }) return previous;
        return ResolveDisplay(settings);
    }

    public CaptureTarget ResolveDisplay(AppSettings settings)
    {
        var display = string.IsNullOrWhiteSpace(settings.DisplayDeviceName)
            ? DisplayRecordingSource.MainMonitor
            : new DisplayRecordingSource(settings.DisplayDeviceName);
        if (display is null)
        {
            throw new InvalidOperationException("Не найден экран для записи.");
        }

        display.RecorderApi = RecorderApi.WindowsGraphicsCapture;
        display.IsBorderRequired = false;
        display.IsCursorCaptureEnabled = RecordingQualityProfile.CaptureMousePointer;
        var displayName = Recorder.GetDisplays()
            .FirstOrDefault(candidate => candidate.DeviceName == display.DeviceName)?.FriendlyName;
        return new CaptureTarget(display, string.IsNullOrWhiteSpace(displayName) ? "Экран" : displayName, false);
    }

    public bool IsTargetAlive(CaptureTarget target) =>
        !target.IsApplication ||
        (IsWindowVisible(target.WindowHandle) &&
         GetWindowThreadProcessId(target.WindowHandle, out var owner) != 0 && owner == target.ProcessId);

    public bool IsLikelyGameActive() => FindGame(GetForegroundWindow()) is not null;

    public bool IsForegroundGame(CaptureTarget target) =>
        target.IsApplication && target.WindowHandle == GetForegroundWindow() && !IsIconic(target.WindowHandle);

    private static CaptureTarget? FindGame(nint handle)
    {
        if (handle == 0 || !IsWindowVisible(handle) || IsIconic(handle) ||
            !GetWindowRect(handle, out var rect) ||
            !CaptureSelectionPolicy.HasGameWindowSize(rect.Right - rect.Left, rect.Bottom - rect.Top) ||
            GetWindowThreadProcessId(handle, out var processId) == 0)
            return null;

        try
        {
            using var process = Process.GetProcessById((int)processId);
            var processName = process.ProcessName;
            if (NonCaptureProcesses.Contains(processName)) return null;

            var buffer = new StringBuilder(256);
            GetClassName(handle, buffer, buffer.Capacity);
            var windowClass = buffer.ToString();
            if (!CaptureSelectionPolicy.IsGameWindow(processName, windowClass, () => process.MainModule?.FileName))
                return null;

            GetWindowText(handle, buffer, buffer.Capacity);
            var title = buffer.ToString().Trim();
            var source = new WindowRecordingSource(handle)
            {
                IsBorderRequired = false,
                IsCursorCaptureEnabled = RecordingQualityProfile.CaptureMousePointer
            };
            return new CaptureTarget(source, title.Length > 0 ? title : processName, true, handle, processId);
        }
        catch (Exception error) when (error is ArgumentException or InvalidOperationException or
            System.ComponentModel.Win32Exception or NotSupportedException)
        {
            // Protected processes and windows which closed during enumeration.
            return null;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    private delegate bool EnumWindowsProc(nint window, nint parameter);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc callback, nint parameter);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(nint window, StringBuilder text, int length);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(nint window, StringBuilder text, int length);

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(nint window);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(nint window);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(nint window, out NativeRect rect);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(nint window, out uint processId);
}
