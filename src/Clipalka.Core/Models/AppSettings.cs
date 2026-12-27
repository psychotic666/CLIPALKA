namespace Clipalka.Core.Models;

public sealed class AppSettings
{
    public string OutputDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "CLIPALKA");

    public int FramesPerSecond { get; set; } = 60;
    public int ReplaySeconds { get; set; } = 30;
    public string? DisplayDeviceName { get; set; }
    public string? OutputAudioDeviceId { get; set; }
    public string? InputAudioDeviceId { get; set; }
    public int OutputVolumePercent { get; set; } = 82;
    public bool CaptureSonarChat { get; set; }
    public int ChatVolumePercent { get; set; } = 82;
    public int MicrophoneVolumePercent { get; set; } = 68;
    public string RecordHotkey { get; set; } = "Ctrl+Shift+R";
    public string ReplayHotkey { get; set; } = "Ctrl+Shift+Z";
    public string MicrophoneHotkey { get; set; } = "Shift+X";
    public string GalleryHotkey { get; set; } = "Ctrl+G";
    public ControllerBinding? ReplayControllerBinding { get; set; }
    public bool StartReplayBufferWithApp { get; set; } = true;
    public bool AutoCaptureGame { get; set; } = true;
    public bool HotkeysOnlyWhileGameActive { get; set; } = true;
    public bool ControllerHotkeysOnlyWhileGameActive { get; set; }
}
