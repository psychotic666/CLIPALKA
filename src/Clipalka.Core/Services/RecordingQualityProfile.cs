namespace Clipalka.Core.Services;

public static class RecordingQualityProfile
{
    public const float OutputVolume = 0.82f;
    public const float MicrophoneVolume = 0.68f;

    // Forced CFR can compact the video timeline when the requested rate is
    // higher than the capture and encoder path can sustain. Audio still runs
    // in real time, which leaves a frozen tail and visible stutter.
    public const bool UseFixedFramerate = false;

    // Game clips do not need a desktop pointer. Some Windows cursor themes make
    // the native cursor path fail every frame and add avoidable capture work.
    public const bool CaptureMousePointer = false;

    public static int VideoBitrateFor(int framesPerSecond) => framesPerSecond switch
    {
        >= 120 => 100_000_000,
        >= 60 => 60_000_000,
        _ => 35_000_000
    };

    public static uint ReplayExportBitrate(uint width, uint height, uint fpsNumerator, uint fpsDenominator, uint sourceBitrate)
    {
        var fps = fpsNumerator > 0 && fpsDenominator > 0 ? (double)fpsNumerator / fpsDenominator : 60;
        var pixelRatio = width > 0 && height > 0 ? (double)width * height / (1920 * 1080) : 1;
        // Anchor at 18 Mbps for 1080p60. Adjacent frames share detail, so
        // doubling the frame rate needs less than double the bitrate.
        var target = 18_000_000 * Math.Pow(pixelRatio, 0.75) * Math.Pow(fps / 60, 0.6);
        var bitrate = (uint)Math.Clamp(Math.Round(target), 2_000_000, 100_000_000);
        return sourceBitrate == 0 ? bitrate : Math.Min(sourceBitrate, bitrate);
    }
}
