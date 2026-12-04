using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.Data;
using FaceSdkDemo.State;

namespace FaceSdkDemo.Pages;

public sealed class AnalyzePage : DetailPage
{
    private readonly ImageFrameView _preview = new("No photo yet");
    private readonly VerticalStackLayout _results = new() { Spacing = 14 };

    public AnalyzePage() : base("Analyze attributes", "Pose, age, gender, quality, liveness and landmarks from a single detection call.")
    {
        Body.Add(_preview);
        var btns = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12 };
        btns.Add(Widgets.PrimaryButton("Camera", () => Run(true), "camera", outlined: true), 0, 0);
        btns.Add(Widgets.PrimaryButton("Analyze", () => Run(false), "analyze"), 1, 0);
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
            var detected = Coerce.Dict(await IdentixiaFaceSdk.DetectLargestAsync(picked.Base64, FaceOps.DetectOptions(pose: true, demographics: true, expression: true, quality: true, landmarks: true, liveness: true)));
            if (detected.Count == 0) { _results.Add(Widgets.VerdictBanner(Verdict.Fail, "No result", "No face found.")); return; }
            var f = Coerce.ParseFace(detected);

            var a = new VerticalStackLayout { Spacing = 0 };
            a.Add(Widgets.SectionHeader("Attributes", "Largest face"));
            a.Add(Widgets.KvRow("Detection confidence", f.DetectionConfidence.ToString("0.00")));
            if (f.Age >= 0) a.Add(Widgets.KvRow("Age (est.)", f.Age.ToString()));
            if (!string.IsNullOrEmpty(f.GenderLabel)) a.Add(Widgets.KvRow("Gender", f.GenderLabel));
            if (f.QualityScore is { } q) a.Add(Widgets.KvRow("Quality", q.ToString("0.00")));
            if (f.LivenessScore is { } ls) a.Add(Widgets.KvRow("Liveness", ls.ToString("0.00")));
            _results.Add(Widgets.Card(a));

            var g = new VerticalStackLayout { Spacing = 0 };
            g.Add(Widgets.SectionHeader("Geometry", "Pose & bounds"));
            if (f.Yaw is { } yaw) g.Add(Widgets.KvRow("Yaw", $"{yaw:0.0}°"));
            if (f.Pitch is { } pitch) g.Add(Widgets.KvRow("Pitch", $"{pitch:0.0}°"));
            if (f.Roll is { } roll) g.Add(Widgets.KvRow("Roll", $"{roll:0.0}°"));
            g.Add(Widgets.KvRow("Landmarks", $"{f.LandmarkCount} points"));
            g.Add(Widgets.KvRow("Bounds", $"{f.Left:0},{f.Top:0} · {f.Right:0},{f.Bottom:0}"));
            _results.Add(Widgets.Card(g));
        }
        catch (Exception e) { _results.Add(Widgets.VerdictBanner(Verdict.Fail, "No result", e.Message)); }
    }
}
