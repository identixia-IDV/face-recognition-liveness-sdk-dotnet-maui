using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics.Platform;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Controls;

public sealed record CamFrame(byte[] Bytes, string Base64, double Width, double Height);

/// <summary>
/// Live camera that previews with CommunityToolkit's CameraView and grabs a
/// frame on an interval as base64 (what the SDK consumes). Mirrors the camera
/// components in the other apps: back-pressure (one capture in flight), an
/// overlay host for prompts/boxes, and a permission/error state.
/// </summary>
public sealed class LiveCameraView : ContentView
{
    private readonly CameraView _camera = new();
    private readonly Grid _overlayHost = new();
    private readonly Label _status = new() { Text = "Starting camera…", HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, TextColor = Colors.White };
    private IDispatcherTimer? _timer;
    private bool _busy;

    public Grid OverlayHost => _overlayHost;
    public event Action<CamFrame>? FrameCaptured;
    public bool Active { get; set; } = true;
    public int IntervalMs { get; set; } = 500;

    public LiveCameraView(double height = 420)
    {
        _camera.MediaCaptured += OnCaptured;
        _camera.MediaCaptureFailed += (_, _) => _busy = false;

        var stack = new Grid { Children = { _camera, _status, _overlayHost } };
        Content = new Border
        {
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 20 },
            HeightRequest = height,
            BackgroundColor = Colors.Black,
            Content = stack,
        };

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            _status.Text = "Camera permission is needed.";
            return;
        }
        try { await _camera.StartCameraPreview(CancellationToken.None); _status.IsVisible = false; }
        catch (Exception ex) { _status.Text = $"Camera error: {ex.Message}"; return; }

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(IntervalMs);
        _timer.Tick += async (_, _) => await Tick();
        _timer.Start();
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        _timer?.Stop();
        try { _camera.StopCameraPreview(); } catch { /* */ }
    }

    private async Task Tick()
    {
        if (!Active || _busy || _camera.IsCameraBusy) return;
        _busy = true;
        try { await _camera.CaptureImage(CancellationToken.None); }
        catch { _busy = false; }
    }

    private async void OnCaptured(object? sender, MediaCapturedEventArgs e)
    {
        try
        {
            using var ms = new MemoryStream();
            await e.Media.CopyToAsync(ms);
            var bytes = ms.ToArray();
            double w = 0, h = 0;
            try { var img = PlatformImage.FromStream(new MemoryStream(bytes)); w = img.Width; h = img.Height; } catch { /* */ }
            var frame = new CamFrame(bytes, Convert.ToBase64String(bytes), w, h);
            MainThread.BeginInvokeOnMainThread(() => FrameCaptured?.Invoke(frame));
        }
        catch { /* */ }
        finally { _busy = false; }
    }
}
