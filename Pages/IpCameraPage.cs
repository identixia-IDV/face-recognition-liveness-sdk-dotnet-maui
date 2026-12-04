using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class IpCameraPage : DetailPage
{
    private readonly ImageFrameView _preview = new("No frames yet");
    private readonly Entry _url = new() { Placeholder = "http://192.168.1.50/snapshot.jpg", Keyboard = Keyboard.Url, FontSize = 15 };
    private readonly VerticalStackLayout _results = new() { Spacing = 14 };
    private readonly Button _toggle;
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(5) };
    private IDispatcherTimer? _timer;
    private bool _fetching;
    private bool _running;

    public IpCameraPage() : base("IP camera", "Run detection on JPEG snapshots pulled from a network camera over HTTP(S).")
    {
        _url.Fg(Palette.OnSurface);
        _toggle = Widgets.PrimaryButton("Start stream", Toggle, "identify");
        Body.Add(_preview);
        Body.Add(_url);
        Body.Add(_toggle);
        Body.Add(_results);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer?.Stop();
        _running = false;
    }

    private void Toggle()
    {
        if (_running) { _timer?.Stop(); _running = false; _toggle.Text = "📷  Start stream"; return; }
        var target = _url.Text?.Trim() ?? "";
        if (!(target.StartsWith("http://") || target.StartsWith("https://"))) { _results.Children.Clear(); _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Stream problem", "Enter a valid http(s) snapshot URL.")); return; }
        _running = true; _toggle.Text = "⏹  Stop"; _results.Children.Clear();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(700);
        _timer.Tick += async (_, _) => await Poll(target);
        _timer.Start();
    }

    private async Task Poll(string target)
    {
        if (_fetching || !_running) return;
        _fetching = true;
        try
        {
            var bytes = await _http.GetByteArrayAsync(target);
            var b64 = Convert.ToBase64String(bytes);
            var detected = Coerce.Dict(await IdentixiaFaceSdk.DetectLargestAsync(b64, FaceOps_DetectOptions()));
            bool has = detected.Count > 0;
            _preview.SetBytes(bytes);
            _results.Children.Clear();
            var col = new VerticalStackLayout { Spacing = 0 };
            col.Add(Widgets.KvRow("Faces in frame", has ? "1" : "0"));
            col.Add(Widgets.KvRow("Detection confidence", has ? Coerce.ParseFace(detected).DetectionConfidence.ToString("0.00") : "0.00"));
            _results.Add(Widgets.Card(col));
        }
        catch (Exception e)
        {
            _results.Children.Clear();
            _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Stream problem", e.Message));
        }
        finally { _fetching = false; }
    }

    private static string FaceOps_DetectOptions() => Data.FaceOps.DetectOptions(quality: true);
}
