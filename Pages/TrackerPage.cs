using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class TrackerPage : DetailPage
{
    private sealed class Track { public long Id; public double L, T, R, B; public string Name = ""; }

    private readonly LiveCameraView _camera = new();
    private readonly GraphicsView _overlay = new();
    private readonly BoxDrawable _drawable = new();
    private readonly VerticalStackLayout _list = new() { Spacing = 10 };
    private readonly Label _count = new();
    private string _trackerId = "";
    private List<Track> _tracks = new();
    private bool _busy;

    public TrackerPage() : base("Tracker", "Follow every face across frames. Name a track or match it to the roster.")
    {
        _overlay.Drawable = _drawable;
        _camera.OverlayHost.Add(_overlay);
        _camera.FrameCaptured += OnFrame;

        Body.Add(_camera);
        Body.Add(WrapCount());
        Body.Add(_list);
        _ = CreateAsync();
    }

    private View WrapCount()
    {
        _count.FontSize = 12.5;
        _count.FontAttributes = FontAttributes.Bold;
        _count.Fg(Palette.OnSurfaceVariant);
        return new HorizontalStackLayout { Spacing = 8, Children = { new Label { Text = "🎯" }, _count } };
    }

    private async Task CreateAsync()
    {
        try { _trackerId = await IdentixiaFaceSdk.TrackerCreateAsync(); } catch { }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _camera.Active = false;
        if (_trackerId.Length > 0) { try { _ = IdentixiaFaceSdk.TrackerCloseAsync(_trackerId); } catch { } }
    }

    private async void OnFrame(CamFrame frame)
    {
        if (_trackerId.Length == 0) return;
        try
        {
            var raw = await IdentixiaFaceSdk.TrackerFeedAsync(_trackerId, frame.Base64);
            var list = new List<Track>();
            if (raw is System.Collections.IEnumerable en and not string)
                foreach (var e in en) list.Add(ParseTrack(Coerce.Dict(e)));
            _tracks = list;
            _drawable.Set(list.Select(t => (t.L, t.T, t.R, t.B, t.Name.Length > 0 ? t.Name : $"#{t.Id}")).ToList(), frame.Width, frame.Height, Palette.Secondary.Now());
            _overlay.Invalidate();
            RebuildList();
        }
        catch { }
    }

    private Track ParseTrack(IDictionary<string, object?> m)
    {
        long id = (long)Coerce.Num(Coerce.Get(m, "trackId", "id", "track"));
        var b = Coerce.Dict(Coerce.Get(m, "bounds", "rect", "box"));
        double l, t, r, bot;
        if (b.ContainsKey("right")) { l = Coerce.Num(Coerce.Get(b, "left")); t = Coerce.Num(Coerce.Get(b, "top")); r = Coerce.Num(Coerce.Get(b, "right")); bot = Coerce.Num(Coerce.Get(b, "bottom")); }
        else { l = Coerce.Num(Coerce.Get(b, "x")); t = Coerce.Num(Coerce.Get(b, "y")); r = l + Coerce.Num(Coerce.Get(b, "width")); bot = t + Coerce.Num(Coerce.Get(b, "height")); }
        return new Track { Id = id, L = l, T = t, R = r, B = bot, Name = Coerce.Str(Coerce.Get(m, "name")) };
    }

    private void RebuildList()
    {
        _count.Text = $"{_tracks.Count} {(_tracks.Count == 1 ? "face" : "faces")} tracked";
        _list.Children.Clear();
        if (_tracks.Count == 0) { _list.Add(Widgets.Card(new Label { Text = "Point the camera at one or more faces." }.Fg(Palette.OnSurfaceVariant))); return; }
        foreach (var t in _tracks)
        {
            var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 4, VerticalOptions = LayoutOptions.Center };
            grid.Add(new Border { WidthRequest = 32, HeightRequest = 32, StrokeThickness = 0, StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 16 }, Content = new Label { Text = t.Id.ToString(), FontAttributes = FontAttributes.Bold, FontSize = 13, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnPrimaryContainer) }.Bg(Palette.PrimaryContainer), 0, 0);
            grid.Add(new Label { Text = t.Name.Length > 0 ? t.Name : "Unnamed track", FontSize = 16, FontAttributes = FontAttributes.Bold, Margin = new Thickness(8, 0), VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnSurface), 1, 0);
            grid.Add(IconBtn("🔍", () => Match(t)), 2, 0);
            grid.Add(IconBtn("✏️", () => Rename(t)), 3, 0);
            grid.Add(IconBtn("✕", () => Purge(t)), 4, 0);
            _list.Add(Widgets.Card(grid, pad: 12));
        }
    }

    private View IconBtn(string glyph, Action onTap)
    {
        var l = new Label { Text = glyph, FontSize = 17, Padding = 8 };
        var tap = new TapGestureRecognizer(); tap.Tapped += (_, _) => onTap(); l.GestureRecognizers.Add(tap);
        return l;
    }

    private async void Rename(Track t)
    {
        var name = await DisplayPromptAsync($"Name track #{t.Id}", "Name", initialValue: t.Name);
        if (!string.IsNullOrWhiteSpace(name)) { try { await IdentixiaFaceSdk.TrackerSetNameAsync(_trackerId, t.Id, name.Trim()); t.Name = name.Trim(); RebuildList(); } catch { } }
    }

    private async void Match(Track t)
    {
        var app = AppState.Current;
        if (app.People.Count == 0) { await DisplayAlert("Tracker", "No one enrolled to match against.", "OK"); return; }
        if (_busy) return; _busy = true;
        try
        {
            var tpl = await IdentixiaFaceSdk.TrackerTemplateForAsync(_trackerId, t.Id);
            if (string.IsNullOrEmpty(tpl)) { await DisplayAlert("Tracker", "No template for this track yet.", "OK"); return; }
            string bestName = ""; double best = 0;
            foreach (var p in app.People) { double sim = await IdentixiaFaceSdk.CompareAsync(tpl, p.Template); if (sim > best) { best = sim; bestName = p.Name; } }
            if (best >= app.Settings.MatchThreshold && bestName.Length > 0) { await IdentixiaFaceSdk.TrackerSetNameAsync(_trackerId, t.Id, bestName); t.Name = bestName; RebuildList(); await DisplayAlert("Tracker", $"Matched: {bestName} ({best:0.00})", "OK"); }
            else await DisplayAlert("Tracker", $"No match (best {best:0.00})", "OK");
        }
        catch (Exception e) { await DisplayAlert("Tracker", e.Message, "OK"); }
        finally { _busy = false; }
    }

    private async void Purge(Track t)
    {
        try { await IdentixiaFaceSdk.TrackerPurgeAsync(_trackerId, t.Id); } catch { }
        _tracks.RemoveAll(x => x.Id == t.Id); RebuildList();
    }
}

/// <summary>Paints tracker boxes mapped from frame pixels to the overlay (object-fit cover).</summary>
public sealed class BoxDrawable : IDrawable
{
    private List<(double L, double T, double R, double B, string Label)> _boxes = new();
    private double _fw, _fh;
    private Color _color = Colors.LimeGreen;

    public void Set(List<(double, double, double, double, string)> boxes, double fw, double fh, Color color)
    {
        _boxes = boxes; _fw = fw; _fh = fh; _color = color;
    }

    public void Draw(ICanvas canvas, RectF rect)
    {
        if (_fw <= 0 || _fh <= 0) return;
        double scale = Math.Max(rect.Width / _fw, rect.Height / _fh);
        double offX = (rect.Width - _fw * scale) / 2;
        double offY = (rect.Height - _fh * scale) / 2;
        canvas.StrokeColor = _color;
        canvas.StrokeSize = 3;
        canvas.FontColor = Colors.White;
        canvas.FontSize = 13;
        foreach (var (l, t, r, b, label) in _boxes)
        {
            float x = (float)(offX + l * scale), y = (float)(offY + t * scale);
            float w = (float)((r - l) * scale), h = (float)((b - t) * scale);
            canvas.DrawRoundedRectangle(x, y, w, h, 8);
            canvas.DrawString(label, x, Math.Max(0, y - 16), HorizontalAlignment.Left);
        }
    }
}
