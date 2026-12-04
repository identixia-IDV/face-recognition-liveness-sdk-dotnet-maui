using Identixia.FaceSdk;
using FaceSdkDemo.Controls;
using FaceSdkDemo.Data;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class EnrollPage : DetailPage
{
    private readonly ImageFrameView _preview = new("No photo yet");
    private readonly VerticalStackLayout _results = new() { Spacing = 14 };
    private readonly Entry _name = new() { Placeholder = "Name (e.g. Jordan Reyes)", FontSize = 15 };
    private readonly Button _save;
    private PickedImage? _img;
    private string _template = "";

    public EnrollPage() : base("Enroll a face", "Detect a face, extract a template and check for duplicates before saving.")
    {
        _name.Fg(Palette.OnSurface);
        _name.TextChanged += (_, _) => UpdateSave();
        _save = Widgets.PrimaryButton("Save to roster", Save);
        SetBottomBar(_save);

        Body.Add(_preview);
        var btns = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12 };
        btns.Add(Widgets.PrimaryButton("Camera", () => Capture(true), "camera", outlined: true), 0, 0);
        btns.Add(Widgets.PrimaryButton("Gallery", () => Capture(false), "gallery", outlined: true), 1, 0);
        Body.Add(btns);
        Body.Add(_results);
        UpdateSave();
    }

    private async void Capture(bool camera)
    {
        var picked = camera ? await PhotoService.CaptureAsync() : await PhotoService.PickAsync();
        if (picked == null) return;
        _img = picked;
        _template = "";
        _preview.SetBytes(picked.Bytes);
        _results.Children.Clear();
        UpdateSave();
        try
        {
            var detected = Coerce.Dict(await IdentixiaFaceSdk.DetectLargestAsync(picked.Base64, FaceOps.DetectOptions(pose: true, quality: true)));
            if (detected.Count == 0) { _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Could not enroll", "No face found. Try a clearer, front-facing photo.")); return; }
            var f = Coerce.ParseFace(detected);
            _template = await IdentixiaFaceSdk.ExtractTemplateAsync(picked.Base64);
            var dup = (await FaceOps.IdentifyAsync(picked.Base64, AppState.Current.People, AppState.Current.Settings.MatchThreshold, 1)).FirstOrDefault();

            var col = new VerticalStackLayout { Spacing = 0 };
            col.Add(Widgets.SectionHeader("Detected face", "Quality"));
            col.Add(Widgets.KvRow("Detection confidence", f.DetectionConfidence.ToString("0.00")));
            if (f.QualityScore is { } q) col.Add(Widgets.KvRow("Image quality", q.ToString("0.00")));
            if (f.Yaw is { } yaw) col.Add(Widgets.KvRow("Pose (yaw / pitch)", $"{yaw:0}° / {(f.Pitch?.ToString("0") ?? "–")}°"));
            col.Add(Widgets.KvRow("Template", $"{_template.Length} B (base64)"));
            _results.Add(Widgets.Card(col));

            if (dup != null) _results.Add(Widgets.VerdictBanner(Verdict.Unknown, "Possible duplicate", $"Looks like {dup.Tag} · {dup.Similarity:0.00}. You can still save."));
            _results.Add(_name);
            UpdateSave();
        }
        catch (Exception e)
        {
            _results.Add(Widgets.VerdictBanner(Verdict.Fail, "Could not enroll", e.Message));
        }
    }

    private void UpdateSave() => _save.IsEnabled = _template.Length > 0 && _name.Text?.Trim().Length > 0;

    private async void Save()
    {
        AppState.Current.AddPerson(new Person { Id = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(), Name = _name.Text!.Trim(), Template = _template, Image = _img?.Base64, CreatedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
        await Shell.Current.GoToAsync("..");
    }
}
