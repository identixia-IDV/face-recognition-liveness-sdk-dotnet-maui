using FaceSdkDemo.Controls;

namespace FaceSdkDemo.Pages;

public sealed class LabPage : TabPage
{
    public LabPage() : base("Every entry point", "SDK lab", "Each public call in the Identixia Face SDK, wired to a screen you can run.")
    {
        Body.Add(Widgets.Eyebrow("Recognition"));
        Body.Add(Widgets.ActionRow("compare", "Compare (1:1)", "Two faces, one similarity score.", () => Go("compare")));
        Body.Add(Widgets.ActionRow("analyze", "Analyze attributes", "Pose, age, gender, quality, liveness, landmarks.", () => Go("analyze")));

        Body.Add(Widgets.Eyebrow("Liveness"));
        Body.Add(Widgets.ActionRow("liveness", "Passive liveness", "Single-frame spoof check with quality.", () => Go("liveness")));
        Body.Add(Widgets.ActionRow("active", "Active liveness", "Challenge-response: blink, smile, turn.", () => Go("active")));

        Body.Add(Widgets.Eyebrow("Live camera"));
        Body.Add(Widgets.ActionRow("tracker", "Tracker", "Multi-face tracking, naming and 1:N match on the stream.", () => Go("tracker")));
        Body.Add(Widgets.ActionRow("ipcamera", "IP camera", "Run detection on JPEG snapshots from a network camera.", () => Go("ipcamera")));
        Body.Add(Widgets.ActionRow("frame", "Frame operations", "Detect, extract and template directly from a frame.", () => Go("frame")));

        Body.Add(Widgets.Eyebrow("SDK"));
        Body.Add(Widgets.ActionRow("license", "License", "Capabilities, machine code and key.", () => Go("license")));
        Body.Add(Widgets.ActionRow("about", "About", "SDK version, model and template format.", () => Go("about")));
    }

    private static async void Go(string route) => await Shell.Current.GoToAsync(route);
}
