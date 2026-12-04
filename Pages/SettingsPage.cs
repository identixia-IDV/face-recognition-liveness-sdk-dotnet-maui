using Microsoft.Maui.Controls.Shapes;
using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class SettingsPage : TabPage
{
    public SettingsPage() : base("This device", "Settings", "Thresholds apply to Identify, Compare and liveness across the app.") { }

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

    private void Build()
    {
        var app = AppState.Current;
        Body.Children.Clear();

        bool ready = app.Status == EngineStatus.Ready;
        var engineGrid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 12, VerticalOptions = LayoutOptions.Center };
        engineGrid.Add(new Border { WidthRequest = 10, HeightRequest = 10, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 5 } }.Bg(Widgets.Dot(ready ? Verdict.Pass : Verdict.Fail)), 0, 0);
        var ecol = new VerticalStackLayout { Spacing = 4 };
        ecol.Add(Widgets.Eyebrow("Engine"));
        ecol.Add(new Label { Text = Coerce.StatusLabel(app.Status), FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        engineGrid.Add(ecol, 1, 0);
        var refresh = new Label { Text = "Refresh", FontAttributes = FontAttributes.Bold }.Fg(Palette.Primary);
        var rtap = new TapGestureRecognizer(); rtap.Tapped += async (_, _) => await app.RefreshEngineAsync(); refresh.GestureRecognizers.Add(rtap);
        engineGrid.Add(refresh, 2, 0);
        Body.Add(Widgets.Card(engineGrid, ready ? Palette.SurfaceLowest : Palette.ErrorContainer));

        var tcol = new VerticalStackLayout { Spacing = 18 };
        tcol.Add(Widgets.SectionHeader("Thresholds", "Tuning"));
        tcol.Add(new StepperView("Match threshold", app.Settings.MatchThreshold, 0.5, 0.99, app.SetMatchThreshold));
        tcol.Add(new StepperView("Liveness threshold", app.Settings.LivenessThreshold, 0.1, 0.95, app.SetLivenessThreshold));
        Body.Add(Widgets.Card(tcol));

        var nav = new VerticalStackLayout { Spacing = 0 };
        nav.Add(NavTile("license", "License", string.IsNullOrEmpty(app.License?.Label) ? "Manage key & capabilities" : app.License!.Label, () => Go("license")));
        nav.Add(new BoxView { HeightRequest = 1 }.Bg(Palette.OutlineVariant));
        nav.Add(NavTile("about", "About", app.Version?.SdkVersion is { Length: > 0 } sv ? $"SDK {sv}" : "SDK details", () => Go("about")));
        Body.Add(Widgets.Card(nav, pad: 0));
    }

    private View NavTile(string glyph, string title, string subtitle, Action onTap)
    {
        var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 12, Padding = 16, VerticalOptions = LayoutOptions.Center };
        grid.Add(new Label { Text = Glyphs.Of(glyph), FontSize = 18, VerticalOptions = LayoutOptions.Center }, 0, 0);
        var col = new VerticalStackLayout { Spacing = 2 };
        col.Add(new Label { Text = title, FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        col.Add(new Label { Text = subtitle, FontSize = 13 }.Fg(Palette.OnSurfaceVariant));
        grid.Add(col, 1, 0);
        grid.Add(new Label { Text = "›", FontSize = 22, VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnSurfaceVariant), 2, 0);
        var tap = new TapGestureRecognizer(); tap.Tapped += (_, _) => onTap(); grid.GestureRecognizers.Add(tap);
        return grid;
    }

    private static async void Go(string route) => await Shell.Current.GoToAsync(route);
}
