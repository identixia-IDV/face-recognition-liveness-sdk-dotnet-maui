using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class ActiveLivenessPage : DetailPage
{
    private readonly LiveCameraView _camera = new();
    private readonly VerticalStackLayout _results = new() { Spacing = 14 };
    private readonly Label _prompt = new() { Text = "Starting…", TextColor = Colors.White, FontSize = 18, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.Center, BackgroundColor = Colors.Black.WithAlpha(0.45f), Padding = new Thickness(16, 14), VerticalOptions = LayoutOptions.Start };
    private readonly BoxView _progress = new() { Color = Colors.White, HeightRequest = 6, HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.End, Margin = 14 };
    private string _sessionId = "";
    private Dictionary<string, object?>? _result;
    private bool _starting = true;

    public ActiveLivenessPage() : base("Active liveness", "Challenge-response from live frames, with passive scoring underneath.")
    {
        _camera.OverlayHost.Add(_prompt);
        _camera.OverlayHost.Add(_progress);
        _camera.FrameCaptured += OnFrame;
        Body.Add(_camera);
        Body.Add(_results);
        _ = StartAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _camera.Active = false;
        if (_sessionId.Length > 0) { try { _ = IdentixiaFaceSdk.ActiveLivenessCancelAsync(_sessionId); } catch { } }
    }

    private async Task StartAsync()
    {
        _starting = true; _result = null; _results.Children.Clear(); _camera.Active = true;
        if (_sessionId.Length > 0) { try { await IdentixiaFaceSdk.ActiveLivenessCancelAsync(_sessionId); } catch { } }
        try { _sessionId = await IdentixiaFaceSdk.ActiveLivenessStartAsync(); _starting = false; _prompt.Text = "Follow the prompts"; }
        catch (Exception e) { _starting = false; _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Could not start", e.Message)); }
    }

    private async void OnFrame(CamFrame frame)
    {
        if (_sessionId.Length == 0 || _result != null || _starting) return;
        try
        {
            var submitted = Coerce.Dict(await IdentixiaFaceSdk.ActiveLivenessSubmitFrameAsync(_sessionId, frame.Base64));
            var state = Coerce.Dict(await IdentixiaFaceSdk.ActiveLivenessGetStateAsync(_sessionId));
            var merged = new Dictionary<string, object?>(submitted);
            foreach (var kv in state) merged[kv.Key] = kv.Value;
            string s = StatusOf(merged);
            if (IsDone(s, merged))
            {
                _result = new Dictionary<string, object?>(Coerce.Dict(await IdentixiaFaceSdk.ActiveLivenessGetResultAsync(_sessionId)));
                _camera.Active = false;
                ShowResult(s);
            }
            else
            {
                _prompt.Text = PromptOf(merged) is { Length: > 0 } p ? p : s;
                UpdateProgress(ProgressOf(merged));
            }
        }
        catch { /* transient */ }
    }

    private void ShowResult(string status)
    {
        _progress.IsVisible = false;
        bool passed = Passed(_result!, status);
        _prompt.Text = passed ? "Live person" : "Not verified";
        _results.Children.Clear();
        _results.Add(Widgets.VerdictBanner(passed ? Verdict.Pass : Verdict.Fail, passed ? "Live person" : "Not verified", $"Status: {(string.IsNullOrEmpty(status) ? "—" : status)}"));
        var again = Widgets.PrimaryButton("Run again", () => _ = StartAsync(), "refresh");
        _results.Add(again);
    }

    private void UpdateProgress(double pct)
    {
        if (_camera.OverlayHost.Width > 0) _progress.WidthRequest = _camera.OverlayHost.Width * Math.Clamp(pct, 0, 1);
    }

    private static string StatusOf(IDictionary<string, object?> m) => Coerce.Str(Coerce.Get(m, "status", "state", "result"));
    private static string PromptOf(IDictionary<string, object?> m) => Coerce.Str(Coerce.Get(m, "prompt", "challenge", "action", "instruction"));
    private static double ProgressOf(IDictionary<string, object?> m)
    {
        if (Coerce.Get(m, "progress") is { } p) return Math.Clamp(Coerce.Num(p), 0, 1);
        var done = Coerce.Get(m, "completed", "step"); var total = Coerce.Get(m, "total", "steps");
        if (done != null && total != null && Coerce.Num(total) > 0) return Math.Clamp(Coerce.Num(done) / Coerce.Num(total), 0, 1);
        return 0;
    }
    private static bool IsDone(string s, IDictionary<string, object?> m)
    {
        if (Coerce.Bool(Coerce.Get(m, "done")) || Coerce.Bool(Coerce.Get(m, "completed")) || Coerce.Bool(Coerce.Get(m, "finished"))) return true;
        var u = s.ToUpperInvariant();
        return u.Contains("PASS") || u.Contains("FAIL") || u.Contains("DONE") || u.Contains("COMPLETE") || u.Contains("SUCCESS") || u.Contains("SPOOF");
    }
    private static bool Passed(IDictionary<string, object?> r, string status)
    {
        if (Coerce.Bool(Coerce.Get(r, "passed")) || Coerce.Bool(Coerce.Get(r, "live")) || Coerce.Bool(Coerce.Get(r, "success"))) return true;
        var u = (StatusOf(r) + " " + status).ToUpperInvariant();
        return u.Contains("PASS") || u.Contains("SUCCESS") || u.Contains("LIVE");
    }
}
