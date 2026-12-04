using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class LicensePage : DetailPage
{
    private readonly VerticalStackLayout _top = new() { Spacing = 14 };
    private readonly Editor _key = new() { HeightRequest = 90, FontSize = 14, AutoSize = EditorAutoSizeOption.Disabled };
    private readonly Button _apply;

    public LicensePage() : base("License")
    {
        _key.Fg(Palette.OnSurface);
        _key.Text = AppState.Current.Settings.LicenseKey;
        _apply = Widgets.PrimaryButton("Apply license & restart", Apply);
        SetBottomBar(_apply);

        Body.Add(_top);
        var keyCard = new VerticalStackLayout { Spacing = 8 };
        keyCard.Add(Widgets.SectionHeader("License key", "Paste"));
        keyCard.Add(_key);
        Body.Add(Widgets.Card(keyCard));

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
        var lic = app.License;
        bool licensed = lic?.Licensed == true;
        _top.Children.Clear();
        _top.Add(Widgets.VerdictBanner(licensed ? Verdict.Pass : Verdict.Fail, licensed ? "Licensed" : "Not licensed", string.IsNullOrEmpty(lic?.Label) ? "Paste a key below to activate." : lic!.Label));

        var caps = new VerticalStackLayout { Spacing = 0 };
        caps.Add(Widgets.SectionHeader("Capabilities", "Entitlements"));
        caps.Add(Widgets.KvRow("Level", lic == null ? "–" : $"{lic.LevelName} ({lic.Level})"));
        caps.Add(Widgets.KvRow("Recognition", lic?.Recognition == true ? "Enabled" : "Off"));
        caps.Add(Widgets.KvRow("Liveness", lic?.Liveness == true ? "Enabled" : "Off"));
        _top.Add(Widgets.Card(caps));

        var mc = new VerticalStackLayout { Spacing = 8 };
        var copy = new Label { Text = "Copy", FontAttributes = FontAttributes.Bold }.Fg(Palette.Primary);
        var ctap = new TapGestureRecognizer();
        ctap.Tapped += async (_, _) => { await Clipboard.Default.SetTextAsync(app.MachineCode); };
        copy.GestureRecognizers.Add(ctap);
        mc.Add(Widgets.SectionHeader("Machine code", "This device", trailing: copy));
        mc.Add(new Label { Text = string.IsNullOrEmpty(app.MachineCode) ? "…" : app.MachineCode, FontFamily = "monospace", LineHeight = 1.4 }.Fg(Palette.OnSurface));
        _top.Add(Widgets.Card(mc));
    }

    private async void Apply()
    {
        _apply.IsEnabled = false;
        await AppState.Current.ApplyLicenseAsync(_key.Text?.Trim() ?? "");
        _apply.IsEnabled = true;
    }
}
