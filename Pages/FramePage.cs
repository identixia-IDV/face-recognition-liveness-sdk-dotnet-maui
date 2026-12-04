using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.Data;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class FramePage : DetailPage
{
    private readonly LiveCameraView _camera = new();
    private readonly Label _faces = new();
    private readonly Label _conf = new();
    private readonly Label _quality = new();
    private readonly VerticalStackLayout _detail = new() { Spacing = 14 };
    private readonly Button _extract;
    private string _lastB64 = "";

    public FramePage() : base("Frame operations", "Live detect, largest-face selection and template extraction on raw frames.")
    {
        _camera.FrameCaptured += OnFrame;
        _extract = Widgets.PrimaryButton("Extract template from frame", Extract, "enroll");
        _extract.IsEnabled = false;

        Body.Add(_camera);
        var metrics = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) } };
        metrics.Add(Tile("Faces", _faces), 0, 0);
        metrics.Add(Tile("Top conf.", _conf), 1, 0);
        metrics.Add(Tile("Quality", _quality), 2, 0);
        Body.Add(Widgets.Card(metrics));
        Body.Add(_detail);
        Body.Add(_extract);
    }

    private static View Tile(string label, Label value)
    {
        value.FontSize = 24; value.FontAttributes = FontAttributes.Bold; value.Text = "–";
        value.Fg(Theme.Palette.OnSurface);
        var col = new VerticalStackLayout { Spacing = 2 };
        col.Add(Widgets.Eyebrow(label));
        col.Add(value);
        return col;
    }

    protected override void OnDisappearing() { base.OnDisappearing(); _camera.Active = false; }

    private async void OnFrame(CamFrame frame)
    {
        _lastB64 = frame.Base64;
        _extract.IsEnabled = true;
        try
        {
            var faces = Coerce.ParseFaces(await IdentixiaFaceSdk.DetectAsync(frame.Base64, FaceOps.DetectOptions(pose: true, quality: true)));
            _faces.Text = faces.Count.ToString();
            var f = faces.Count == 0 ? null : faces.OrderByDescending(Area).First();
            _conf.Text = f == null ? "–" : f.DetectionConfidence.ToString("0.00");
            _quality.Text = f?.QualityScore is { } q ? q.ToString("0.00") : "–";
            _detail.Children.Clear();
            if (f != null)
            {
                var col = new VerticalStackLayout { Spacing = 0 };
                col.Add(Widgets.SectionHeader("Largest face", "detectLargest"));
                if (f.Yaw is { } yaw) col.Add(Widgets.KvRow("Pose (yaw/pitch/roll)", $"{yaw:0}° / {(f.Pitch?.ToString("0") ?? "–")}° / {(f.Roll?.ToString("0") ?? "–")}°"));
                col.Add(Widgets.KvRow("Bounds", $"{f.Left:0},{f.Top:0} · {f.Right:0},{f.Bottom:0}"));
                _detail.Add(Widgets.Card(col));
            }
        }
        catch { }
    }

    private static double Area(FaceObservation f) => (f.Right - f.Left) * (f.Bottom - f.Top);

    private async void Extract()
    {
        if (_lastB64.Length == 0) return;
        _extract.IsEnabled = false;
        try
        {
            var tpl = await IdentixiaFaceSdk.ExtractTemplateAsync(_lastB64);
            _detail.Add(Widgets.Card(Widgets.KvRow("Template", $"{tpl.Length} B (base64)")));
        }
        catch { }
        finally { _extract.IsEnabled = true; }
    }
}
