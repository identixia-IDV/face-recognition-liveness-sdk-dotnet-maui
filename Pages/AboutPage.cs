using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class AboutPage : DetailPage
{
    public AboutPage() : base("About")
    {
        var app = AppState.Current;
        var v = app.Version;

        var intro = new VerticalStackLayout { Spacing = 6 };
        intro.Add(new Image { Source = "identixia_logo.png", HeightRequest = 26, HorizontalOptions = LayoutOptions.Start });
        intro.Add(new Label { Text = "Identixia Face SDK", FontSize = 20, FontAttributes = FontAttributes.Bold, Margin = new Thickness(0, 8, 0, 0) }.Fg(Palette.OnSurface));
        intro.Add(new Label { Text = "On-device face detection, recognition and liveness. This .NET MAUI sample calls the published Identixia.FaceSdk binder — the same engine as the native app.", FontSize = 14, LineHeight = 1.45 }.Fg(Palette.OnSurfaceVariant));
        Body.Add(Widgets.Card(intro));

        var build = new VerticalStackLayout { Spacing = 0 };
        build.Add(Widgets.SectionHeader("Build", "Version"));
        build.Add(Widgets.KvRow("SDK version", string.IsNullOrEmpty(v?.SdkVersion) ? "–" : v!.SdkVersion));
        build.Add(Widgets.KvRow("Model", string.IsNullOrEmpty(v?.ModelId) ? "–" : v!.ModelId));
        build.Add(Widgets.KvRow("Template format", v == null ? "–" : $"v{v.TemplateFormatVersion}"));
        build.Add(Widgets.KvRow("Template size", v == null ? "–" : $"{v.TemplateSizeBytes} B"));
        Body.Add(Widgets.Card(build));

        var privacyRow = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 12, VerticalOptions = LayoutOptions.Center };
        privacyRow.Add(new Label { Text = "🔒", FontSize = 20, VerticalOptions = LayoutOptions.Center }, 0, 0);
        privacyRow.Add(new Label { Text = "Every template, image and score stays on this device. Nothing is sent to Identixia.", FontSize = 14, LineHeight = 1.4 }.Fg(Palette.OnSecondaryContainer), 1, 0);
        Body.Add(Widgets.Card(privacyRow, Palette.SecondaryContainer));
    }
}
