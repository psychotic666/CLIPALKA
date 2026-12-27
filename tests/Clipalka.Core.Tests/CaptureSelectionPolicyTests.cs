using Clipalka.Core.Services;

namespace Clipalka.Core.Tests;

public sealed class CaptureSelectionPolicyTests
{
    [Theory]
    [InlineData(640, 480, true)]
    [InlineData(320, 240, true)]
    [InlineData(0, 0, false)]
    [InlineData(200, 100, false)]
    public void WindowedGame_DoesNotRequireThirtyPercentOfMonitor(int width, int height, bool expected) =>
        Assert.Equal(expected, CaptureSelectionPolicy.HasGameWindowSize(width, height));

    [Theory]
    [InlineData("RobloxPlayerBeta")]
    [InlineData("robloxplayerbeta")]
    [InlineData("Windows10Universal")]
    [InlineData("FortniteClient-Win64-Shipping")]
    [InlineData("RocketLeague")]
    [InlineData("CS2")]
    [InlineData("dota2")]
    [InlineData("Hearthstone")]
    public void RecognizesGameEvenWhenWindowsProtectsItsExecutable(string process) =>
        Assert.True(CaptureSelectionPolicy.IsGameWindow(process, "Window", () => throw new UnauthorizedAccessException()));

    [Theory]
    [InlineData("ExitLag", "UnityWndClass")]
    [InlineData("exitlagpmservice", "UnrealWindow")]
    [InlineData("ChatGPT", "Window")]
    [InlineData("ChatGPTDesktop", "Chrome_WidgetWin_1")]
    [InlineData("Codex", "Window")]
    [InlineData("RobloxPlayerBetaLauncher", "Window")]
    [InlineData("HearthstoneDeckTracker", "Window")]
    [InlineData("GameOverlayUI", "Window")]
    public void UtilitiesDoNotQualifyEvenInGameFolder(string process, string windowClass) =>
        Assert.False(CaptureSelectionPolicy.IsGameWindow(process, windowClass, () => @"C:\Steam\steamapps\common\SomeGame\tool.exe"));

    [Fact]
    public void UnlistedWindowsNeedGameEvidence()
    {
        Assert.False(CaptureSelectionPolicy.IsGameWindow("DesktopApp", "Window", () => null));
        Assert.True(CaptureSelectionPolicy.IsGameWindow("OtherGame", "UnityWndClass", () => null));
        Assert.True(CaptureSelectionPolicy.IsGameWindow("OtherGame", "Window", () => @"C:\Steam\steamapps\common\Game\Game.exe"));
    }

    [Theory]
    [InlineData(true, true, true, false, true)]
    [InlineData(true, true, true, true, false)]
    [InlineData(true, true, false, false, false)]
    [InlineData(true, false, false, false, true)]
    [InlineData(false, true, true, false, true)]
    [InlineData(false, true, false, false, false)]
    public void ReplayFollowsGameChangesAndKeepsLiveGameOnAltTab(
        bool currentIsApplication, bool currentIsAlive, bool candidateIsApplication, bool sameWindow, bool expected) =>
        Assert.Equal(expected, CaptureSelectionPolicy.ShouldReplaceReplayTarget(
            currentIsApplication, currentIsAlive, candidateIsApplication, sameWindow));
}
