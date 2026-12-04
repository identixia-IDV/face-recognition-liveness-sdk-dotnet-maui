using FaceSdkDemo.Controls;
using FaceSdkDemo.Data;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class IdentifyPage : TabPage
{
    private readonly ImageFrameView _preview = new("No probe yet");
    private readonly VerticalStackLayout _results = new() { Spacing = 14 };
    private readonly Button _camera;
    private readonly Button _identify;

    public IdentifyPage() : base("1:N search", "Identify", "Search a probe face against the on-device roster.")
    {
        _camera = Widgets.PrimaryButton("Camera", () => Run(true), "camera", outlined: true);
        _identify = Widgets.PrimaryButton("Identify", () => Run(false), "identify");
        var btns = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12 };
        btns.Add(_camera, 0, 0);
        btns.Add(_identify, 1, 0);
        Body.Add(_preview);
        Body.Add(btns);
        Body.Add(_results);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        bool has = AppState.Current.People.Count > 0;
        _camera.IsEnabled = has;
        _identify.IsEnabled = has;
    }

    private async void Run(bool camera)
    {
        var app = AppState.Current;
        var picked = camera ? await PhotoService.CaptureAsync() : await PhotoService.PickAsync();
        if (picked == null) return;
        _preview.SetBytes(picked.Bytes);
        _results.Children.Clear();
        try
        {
            var threshold = app.Settings.MatchThreshold;
            var candidates = await FaceOps.IdentifyAsync(picked.Base64, app.People, threshold);
            if (candidates.Count == 0) { _results.Add(Widgets.VerdictBanner(Verdict.Fail, "No match", "No enrolled face scored above the match threshold.")); return; }
            var best = candidates[0];
            bool pass = best.Similarity >= threshold;
            _results.Add(Widgets.VerdictBanner(pass ? Verdict.Pass : Verdict.Fail, pass ? $"Match: {best.Tag}" : "Below threshold", $"Best similarity {best.Similarity:0.000} · threshold {threshold:0.00}"));

            var col = new VerticalStackLayout { Spacing = 0 };
            col.Add(Widgets.SectionHeader("Candidates", "Ranked"));
            for (int i = 0; i < candidates.Count; i++) col.Add(CandidateRow(i + 1, candidates[i], candidates[i].Similarity >= threshold));
            _results.Add(Widgets.Card(col));
        }
        catch (Exception e)
        {
            _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Identify failed", e.Message));
        }
    }

    private View CandidateRow(int rank, Candidate c, bool pass)
    {
        var col = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(0, 8) };
        var row = new Grid { ColumnDefinitions = { new ColumnDefinition(26), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        row.Add(new Label { Text = rank.ToString(), FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurfaceVariant), 0, 0);
        row.Add(new Label { Text = string.IsNullOrEmpty(c.Tag) ? "Unknown" : c.Tag, FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface), 1, 0);
        var score = new Label { Text = c.Similarity.ToString("0.000"), FontSize = 16, FontAttributes = FontAttributes.Bold };
        score.SetAppThemeColor(Label.TextColorProperty, pass ? Palette.Secondary.L : Palette.OnSurfaceVariant.L, pass ? Palette.Secondary.D : Palette.OnSurfaceVariant.D);
        row.Add(score, 2, 0);
        col.Add(row);

        var track = new Grid { HeightRequest = 6 };
        track.Add(new BoxView { HeightRequest = 6, CornerRadius = 3 }.Bg(Palette.SurfaceHighest));
        var fill = new BoxView { HeightRequest = 6, CornerRadius = 3, HorizontalOptions = LayoutOptions.Start };
        fill.SetAppThemeColor(BoxView.ColorProperty, pass ? Palette.Secondary.L : Palette.Outline.L, pass ? Palette.Secondary.D : Palette.Outline.D);
        track.Add(fill);
        track.SizeChanged += (_, _) => { if (track.Width > 0) fill.WidthRequest = track.Width * Math.Clamp(c.Similarity, 0, 1); };
        col.Add(track);
        return col;
    }
}
