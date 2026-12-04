using Microsoft.Maui.Controls.Shapes;
using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class OverviewPage : TabPage
{
    public OverviewPage() : base(
        "Identixia · on-device",
        "Face recognition and liveness",
        "Every template, image and score in this app stays on the phone. Nothing is sent to Identixia.",
        new Image { Source = "identixia_logo.png", HeightRequest = 26, HorizontalOptions = LayoutOptions.Start })
    {
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AppState.Current.Changed += Build;
        Build();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        AppState.Current.Changed -= Build;
    }

    private static Label LinkText(string text, Action onTap)
    {
        var l = new Label { Text = text, FontAttributes = FontAttributes.Bold }.Fg(Palette.Primary);
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => onTap();
        l.GestureRecognizers.Add(tap);
        return l;
    }

    private void Build()
    {
        var app = AppState.Current;
        Body.Children.Clear();

        Body.Add(EngineCard(app));
        Body.Add(Widgets.SectionHeader("Start here", "Actions"));
        Body.Add(Widgets.ActionRow("enroll", "Enroll a face", "Detect, extract a template and check for duplicates before saving.", () => RequireReady(() => Go("enroll"))));
        Body.Add(Widgets.ActionRow("identify", "Identify (1:N)", "Search every enrolled face, from the camera or from a photo.", () => RequireReady(() => GoTab("//Identify"))));
        Body.Add(Widgets.ActionRow("liveness", "Passive liveness", "Score a real face against a photo or a screen — with image quality.", () => RequireReady(() => Go("liveness"))));
        Body.Add(Widgets.ActionRow("active", "Active liveness", "Blink, smile, turn — challenge and response, with passive scoring underneath.", () => RequireReady(() => Go("active"))));
        Body.Add(Widgets.ActionRow("analyze", "Analyze attributes", "Pose, age, gender, expression, quality and landmarks in one call.", () => RequireReady(() => Go("analyze"))));
        Body.Add(Widgets.ActionRow("compare", "Compare two faces (1:1)", "Two templates, one similarity score against your threshold.", () => RequireReady(() => Go("compare"))));
        Body.Add(DeviceCard(app));
        Body.Add(LabCard());
    }

    private void RequireReady(Action action)
    {
        if (AppState.Current.Status == EngineStatus.Ready)
        {
            action();
            return;
        }
        Go("license");
    }

    private View EngineCard(AppState app)
    {
        bool ready = app.Status == EngineStatus.Ready;
        bool starting = app.Status == EngineStatus.Initializing;
        var verdict = ready ? Verdict.Pass : starting ? Verdict.Unknown : Verdict.Fail;
        var lic = app.License;

        var col = new VerticalStackLayout { Spacing = 0 };
        var head = new HorizontalStackLayout { Spacing = 10, VerticalOptions = LayoutOptions.Center };
        head.Add(new Border { WidthRequest = 10, HeightRequest = 10, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 5 } }.Bg(Widgets.Dot(verdict)));
        var titleCol = new VerticalStackLayout { Spacing = 4 };
        titleCol.Add(Widgets.Eyebrow("Engine"));
        titleCol.Add(new Label { Text = Coerce.StatusLabel(app.Status), FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        head.Add(titleCol);
        col.Add(head);

        var pills = new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(0, 14, 0, 0) };
        pills.Add(Widgets.StatusPill(lic?.Recognition == true ? "Recognition" : "No recognition", lic?.Recognition == true ? Verdict.Pass : Verdict.Fail));
        pills.Add(Widgets.StatusPill(lic?.Liveness == true ? "Liveness" : "No liveness", lic?.Liveness == true ? Verdict.Pass : Verdict.Fail));
        col.Add(pills);

        var licRow = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, Margin = new Thickness(0, 12, 0, 0), VerticalOptions = LayoutOptions.Center };
        licRow.Add(Widgets.Tag(string.IsNullOrEmpty(lic?.Label) ? "Unlicensed" : lic!.Label), 0, 0);
        licRow.Add(LinkText(ready ? "License" : "Fix license", () => Go("license")), 1, 0);
        col.Add(licRow);

        if (!ready && !starting && !string.IsNullOrEmpty(app.LastError))
            col.Add(new Label { Text = app.LastError, FontSize = 12.5, Margin = new Thickness(0, 6, 0, 0) }.Fg(Palette.OnErrorContainer));

        return Widgets.Card(col, ready || starting ? Palette.SurfaceLowest : Palette.ErrorContainer);
    }

    private View DeviceCard(AppState app)
    {
        int n = app.People.Count;
        var col = new VerticalStackLayout { Spacing = 0 };
        col.Add(Widgets.SectionHeader("This device", "Current settings", trailing: LinkText("Change", () => GoTab("//Settings"))));
        var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, Margin = new Thickness(0, 16, 0, 0) };
        row.Add(Widgets.MetricTile("Enrolled", n.ToString(), n == 1 ? "person" : "people"), 0, 0);
        row.Add(Widgets.MetricTile("Match at", app.Settings.MatchThreshold.ToString("0.00"), "similarity"), 1, 0);
        row.Add(Widgets.MetricTile("Live at", app.Settings.LivenessThreshold.ToString("0.00"), "threshold"), 2, 0);
        col.Add(row);
        return Widgets.Card(col);
    }

    private View LabCard()
    {
        var col = new VerticalStackLayout { Spacing = 0 };
        col.Add(Widgets.SectionHeader("SDK lab", "Every entry point", "Tracker, frame operations, IP camera and the raw license calls."));
        var btn = Widgets.PrimaryButton("Open the lab", () => RequireReady(() => GoTab("//Lab")), "lab");
        btn.HorizontalOptions = LayoutOptions.Start;
        btn.Margin = new Thickness(0, 14, 0, 0);
        col.Add(btn);
        return Widgets.Card(col);
    }

    private static async void Go(string route) => await Shell.Current.GoToAsync(route);
    private static async void GoTab(string route) => await Shell.Current.GoToAsync(route);
}
