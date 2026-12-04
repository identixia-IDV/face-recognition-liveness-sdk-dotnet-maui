using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.Data;
using FaceSdkDemo.State;

namespace FaceSdkDemo.Pages;

public sealed class LivenessPage : DetailPage
{
    private readonly ImageFrameView _preview = new("No photo yet");
    private readonly VerticalStackLayout _results = new() { Spacing = 14 };

    public LivenessPage() : base("Passive liveness", "Score a real face against a printed photo or a screen replay, with image quality.")
    {
        Body.Add(_preview);
        var btns = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12 };
        btns.Add(Widgets.PrimaryButton("Camera", () => Run(true), "camera", outlined: true), 0, 0);
        btns.Add(Widgets.PrimaryButton("Check", () => Run(false), "liveness"), 1, 0);
        Body.Add(btns);
        Body.Add(_results);
    }

    private async void Run(bool camera)
    {
        var picked = camera ? await PhotoService.CaptureAsync() : await PhotoService.PickAsync();
        if (picked == null) return;
        _preview.SetBytes(picked.Bytes);
        _results.Children.Clear();
        try
        {
            var r = Coerce.Dict(await IdentixiaFaceSdk.CheckLivenessAsync(picked.Base64));
            double threshold = AppState.Current.Settings.LivenessThreshold;
            double? score = Coerce.OptNum(Coerce.Get(r, "score", "livenessScore", "liveness"));
            double? quality = Coerce.OptNum(Coerce.Get(r, "quality", "qualityScore"));
            bool live = score is { } s && s >= threshold;
            _results.Add(Widgets.VerdictBanner(
                score == null ? Verdict.Unknown : live ? Verdict.Pass : Verdict.Fail,
                score == null ? "No score returned" : live ? "Live face" : "Spoof / not live",
                score == null ? null : $"Score {score:0.000} · threshold {threshold:0.00}"));
            if (score != null || quality != null)
            {
                var col = new VerticalStackLayout { Spacing = 0 };
                if (score is { } sc) col.Add(Widgets.KvRow("Liveness score", sc.ToString("0.0000")));
                if (quality is { } qq) col.Add(Widgets.KvRow("Image quality", qq.ToString("0.000")));
                col.Add(Widgets.KvRow("Live threshold", threshold.ToString("0.00")));
                _results.Add(Widgets.Card(col));
            }
        }
        catch (Exception e) { _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Liveness failed", e.Message)); }
    }
}
