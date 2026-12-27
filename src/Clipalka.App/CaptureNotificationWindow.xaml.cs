using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using FormsScreen = System.Windows.Forms.Screen;

namespace Clipalka.App;

public partial class CaptureNotificationWindow : Window
{
    private const int GwlExStyle = -20;
    private const int WsExTransparent = 0x00000020;
    private const int WsExToolWindow = 0x00000080;
    private const int WsExNoActivate = 0x08000000;
    private const uint WdaExcludeFromCapture = 0x00000011;
    private bool _isDismissing;
    public bool IsSavingReplay { get; private set; }

    internal static CaptureNotificationWindow CreateBackgroundHint() =>
        new(Services.CaptureNotificationKind.BackgroundHint,
            "CLIPALKA работает в фоне", "Дважды нажми на значок в трее,\nчтобы открыть приложение.");

    public CaptureNotificationWindow(string duration, bool saved)
        : this(Services.CaptureNotificationKind.Replay, "", "")
    {
        Width = 315;
        Height = 73;
        Details.Visibility = Visibility.Collapsed;
        TurboReplay.Visibility = Visibility.Visible;
        IsSavingReplay = true;
        DurationLabel.Text = duration;
        if (saved) CompleteReplay(duration);
    }

    public void CompleteReplay(string duration)
    {
        IsSavingReplay = false;
        Spin.BeginAnimation(RotateTransform.AngleProperty, null);
        ReplayGlyph.Data = (Geometry)FindResource("CheckIcon");
        ReplayTitle.Text = "КЛИП СОХРАНЁН";
        DurationLabel.Text = duration;
        if (!IsLoaded) return;
        if (SystemParameters.ClientAreaAnimation)
            ReplayGlyph.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150)));
        DismissAfterDelay();
    }

    public CaptureNotificationWindow(
        Services.CaptureNotificationKind kind,
        string title,
        string message)
    {
        InitializeComponent();
        TitleText.Text = title;
        MessageText.Text = message;
        ApplyKind(kind);
        SourceInitialized += Window_SourceInitialized;
        Loaded += Window_Loaded;
    }

    public void Dismiss()
    {
        if (_isDismissing)
        {
            return;
        }

        _isDismissing = true;
        Close();
    }

    private void Window_SourceInitialized(object? sender, EventArgs e)
    {
        var handle = new WindowInteropHelper(this).Handle;
        var style = GetWindowLongPtr(handle, GwlExStyle).ToInt64();
        SetWindowLongPtr(handle, GwlExStyle, new nint(style | WsExTransparent | WsExToolWindow | WsExNoActivate));
        SetWindowDisplayAffinity(handle, WdaExcludeFromCapture);
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        PositionOnActiveScreen();
        var targetLeft = Left;
        if (SystemParameters.ClientAreaAnimation)
        {
            Left += TurboReplay.Visibility == Visibility.Visible ? ActualWidth + 32 : 20;
            Opacity = 0;
            BeginAnimation(LeftProperty, new DoubleAnimation(Left, targetLeft, TimeSpan.FromMilliseconds(180))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            });
            BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150)));
        }

        if (IsSavingReplay)
        {
            if (SystemParameters.ClientAreaAnimation)
                Spin.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(840))
                    { RepeatBehavior = RepeatBehavior.Forever });
            return;
        }
        DismissAfterDelay();
    }

    private async void DismissAfterDelay()
    {
        await Task.Delay(2800);
        if (_isDismissing)
        {
            return;
        }

        _isDismissing = true;
        if (!SystemParameters.ClientAreaAnimation)
        {
            Close();
            return;
        }
        var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(180));
        fade.Completed += (_, _) => Close();
        BeginAnimation(OpacityProperty, fade);
    }

    private void PositionOnActiveScreen()
    {
        var foreground = GetForegroundWindow();
        var screen = FormsScreen.FromHandle(foreground);
        var source = PresentationSource.FromVisual(this);
        var fromDevice = source?.CompositionTarget?.TransformFromDevice ?? Matrix.Identity;
        var topLeft = fromDevice.Transform(new Point(screen.WorkingArea.Left, screen.WorkingArea.Top));
        var bottomRight = fromDevice.Transform(new Point(screen.WorkingArea.Right, screen.WorkingArea.Bottom));
        Left = bottomRight.X - ActualWidth - 22;
        Top = AppMark.Visibility == Visibility.Visible
            ? bottomRight.Y - ActualHeight - 12
            : topLeft.Y + 22;
    }

    private void ApplyKind(Services.CaptureNotificationKind kind)
    {
        if (kind == Services.CaptureNotificationKind.BackgroundHint)
        {
            IconPath.Visibility = AccentBar.Visibility = AccentGap.Visibility = Visibility.Collapsed;
            AppMark.Visibility = Visibility.Visible;
            return;
        }
        var icon = kind switch
        {
            Services.CaptureNotificationKind.Recording => "CaptureIcon",
            Services.CaptureNotificationKind.Replay => "ClockIcon",
            Services.CaptureNotificationKind.Microphone => "MicIcon",
            Services.CaptureNotificationKind.Error => "WarningIcon",
            _ => "CheckIcon"
        };
        if (kind == Services.CaptureNotificationKind.Error)
            AccentBar.Background = (Brush)FindResource("DangerBrush");
        IconPath.Data = (Geometry)FindResource(icon);
    }

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern nint GetWindowLongPtr(nint window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern nint SetWindowLongPtr(nint window, int index, nint newLong);

    [DllImport("user32.dll")]
    private static extern bool SetWindowDisplayAffinity(nint window, uint affinity);
}
