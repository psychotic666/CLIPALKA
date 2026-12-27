using Clipalka.Core.Services;

namespace Clipalka.Core.Tests;

public sealed class RecordingQualityProfileTests
{
    [Fact]
    public void CaptureTiming_DoesNotForceFramesTheEncoderCannotSustain()
    {
        Assert.False(RecordingQualityProfile.UseFixedFramerate);
    }

    [Fact]
    public void GameCapture_DoesNotRequestMouseFrames()
    {
        Assert.False(RecordingQualityProfile.CaptureMousePointer);
    }

    [Theory]
    [InlineData(30, 35_000_000)]
    [InlineData(60, 60_000_000)]
    [InlineData(120, 100_000_000)]
    public void VideoBitrateFor_ProvidesFastMotionHeadroom(int fps, int expected)
    {
        Assert.Equal(expected, RecordingQualityProfile.VideoBitrateFor(fps));
    }

    [Theory]
    [InlineData(1920, 1080, 60, 1, 90000000, 18000000, 18000000)]
    [InlineData(1920, 1080, 120, 1, 0, 27000000, 28000000)]
    [InlineData(2560, 1440, 60000, 1001, 0, 27000000, 28000000)]
    [InlineData(1920, 1080, 60, 1, 8000000, 8000000, 8000000)]
    [InlineData(0, 0, 0, 0, 0, 18000000, 18000000)]
    public void ReplayExportBitrate_SizesForSourceFormat(uint width, uint height, uint num, uint den,
        uint source, uint minimum, uint maximum)
    {
        Assert.InRange(RecordingQualityProfile.ReplayExportBitrate(width, height, num, den, source), minimum, maximum);
    }
}
