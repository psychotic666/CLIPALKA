using Clipalka.Core.Models;

namespace Clipalka.Core.Services;

public static class CaptureSettingsPolicy
{
    public static bool RequiresReplayRestart(AppSettings before, AppSettings after) =>
        before.FramesPerSecond != after.FramesPerSecond || before.ReplaySeconds != after.ReplaySeconds ||
        before.DisplayDeviceName != after.DisplayDeviceName || before.InputAudioDeviceId != after.InputAudioDeviceId ||
        before.OutputAudioDeviceId != after.OutputAudioDeviceId || before.AutoCaptureGame != after.AutoCaptureGame ||
        before.CaptureSonarChat != after.CaptureSonarChat;

    public static DeviceOption? AdditionalChatOutput(IEnumerable<DeviceOption> outputs, string? primaryId)
    {
        if (string.IsNullOrWhiteSpace(primaryId)) return null;
        var chat = outputs.FirstOrDefault(device => device.IsSonarChat && !string.IsNullOrWhiteSpace(device.Id));
        return chat is null || chat.Id.Equals(primaryId, StringComparison.OrdinalIgnoreCase) ? null : chat;
    }

    public static float Gain(int percent) => Math.Clamp(percent, 0, 100) / 100f;
    public static float InterpolateGain(float from, float to, int step, int steps) =>
        from + (to - from) * Math.Clamp((float)step / Math.Max(1, steps), 0, 1);
}
