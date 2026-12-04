using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.Data;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class ComparePage : DetailPage
{
    private readonly ImageFrameView _a = new("Tap to pick", 150);
    private readonly ImageFrameView _b = new("Tap to pick", 150);
    private readonly VerticalStackLayout _results = new() { Spacing = 14 };
    private readonly Button _compare;
    private string _tplA = "", _tplB = "";

    public ComparePage() : base("Compare (1:1)", "Extract a template from each face and score their similarity against your threshold.")
    {
        _compare = Widgets.PrimaryButton("Compare faces", Compare);
        SetBottomBar(_compare);

        var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12 };
        grid.Add(FacePicker("Face A", _a, true), 0, 0);
        grid.Add(FacePicker("Face B", _b, false), 1, 0);
        Body.Add(grid);
        Body.Add(_results);
        UpdateEnabled();
    }

    private View FacePicker(string label, ImageFrameView frame, bool isA)
    {
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => Pick(isA, frame);
        frame.GestureRecognizers.Add(tap);
        var col = new VerticalStackLayout { Spacing = 8 };
        col.Add(frame);
        col.Add(new Label { Text = label, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        return col;
    }

    private async void Pick(bool isA, ImageFrameView frame)
    {
        var picked = await PhotoService.PickAsync();
        if (picked == null) return;
        frame.SetBytes(picked.Bytes);
        _results.Children.Clear();
        try
        {
            var tpl = await IdentixiaFaceSdk.ExtractTemplateAsync(picked.Base64);
            if (isA) _tplA = tpl; else _tplB = tpl;
            if (string.IsNullOrEmpty(tpl)) _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Problem", $"No face found in {(isA ? "face A" : "face B")}."));
        }
        catch (Exception e) { _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Problem", e.Message)); }
        UpdateEnabled();
    }

    private void UpdateEnabled() => _compare.IsEnabled = _tplA.Length > 0 && _tplB.Length > 0;

    private async void Compare()
    {
        _results.Children.Clear();
        try
        {
            double sim = await IdentixiaFaceSdk.CompareAsync(_tplA, _tplB);
            double threshold = AppState.Current.Settings.MatchThreshold;
            bool pass = sim >= threshold;
            _results.Add(Widgets.VerdictBanner(pass ? Verdict.Pass : Verdict.Fail, pass ? "Same person" : "Different person", $"Similarity {sim:0.000} · threshold {threshold:0.00}"));
            var col = new VerticalStackLayout { Spacing = 10 };
            var track = new Grid { HeightRequest = 8 };
            track.Add(new BoxView { HeightRequest = 8, CornerRadius = 4 }.Bg(Palette.SurfaceHighest));
            var fill = new BoxView { HeightRequest = 8, CornerRadius = 4, HorizontalOptions = LayoutOptions.Start };
            fill.SetAppThemeColor(BoxView.ColorProperty, pass ? Palette.Secondary.L : Palette.ErrorC.L, pass ? Palette.Secondary.D : Palette.ErrorC.D);
            track.Add(fill);
            track.SizeChanged += (_, _) => { if (track.Width > 0) fill.WidthRequest = track.Width * Math.Clamp(sim, 0, 1); };
            col.Add(track);
            col.Add(Widgets.KvRow("Similarity", sim.ToString("0.0000")));
            col.Add(Widgets.KvRow("Match threshold", threshold.ToString("0.00")));
            _results.Add(Widgets.Card(col));
        }
        catch (Exception e) { _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Problem", e.Message)); }
    }
}
