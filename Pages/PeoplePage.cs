using Microsoft.Maui.Controls.Shapes;
using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class PeoplePage : TabPage
{
    public PeoplePage() : base("On-device roster", "People", "Templates stay on this phone.") { }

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
        var people = AppState.Current.People;
        Body.Children.Clear();

        if (people.Count == 0)
        {
            var empty = new VerticalStackLayout { Spacing = 6, HorizontalOptions = LayoutOptions.Center, Padding = new Thickness(0, 10) };
            empty.Add(new Label { Text = "👥", FontSize = 36, HorizontalOptions = LayoutOptions.Center });
            empty.Add(new Label { Text = "No one enrolled yet", FontSize = 16, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center }.Fg(Palette.OnSurface));
            empty.Add(new Label { Text = "Enroll a face to build the gallery that Identify searches against.", HorizontalTextAlignment = TextAlignment.Center }.Fg(Palette.OnSurfaceVariant));
            var btn = Widgets.PrimaryButton("Enroll a face", () => Go(), "enroll");
            btn.Margin = new Thickness(0, 16, 0, 0);
            empty.Add(btn);
            Body.Add(Widgets.Card(empty));
            return;
        }

        foreach (var p in people) Body.Add(PersonTile(p));
        var fab = Widgets.PrimaryButton("Enroll a face", () => Go(), "enroll");
        fab.Margin = new Thickness(0, 6, 0, 0);
        Body.Add(fab);
    }

    private View PersonTile(Person p)
    {
        var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 14, VerticalOptions = LayoutOptions.Center };

        View avatar;
        var bytes = TryBytes(p.Image);
        if (bytes != null)
        {
            avatar = new Border { WidthRequest = 52, HeightRequest = 52, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 26 }, Content = new Image { Source = ImageSource.FromStream(() => new MemoryStream(bytes)), Aspect = Aspect.AspectFill } };
        }
        else
        {
            avatar = new Border { WidthRequest = 52, HeightRequest = 52, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 26 }, Content = new Label { Text = Initials(p.Name), FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnPrimaryContainer) }.Bg(Palette.PrimaryContainer);
        }
        grid.Add(avatar, 0, 0);

        var texts = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
        texts.Add(new Label { Text = string.IsNullOrEmpty(p.Name) ? "Unnamed" : p.Name, FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        texts.Add(new Label { Text = Ago(p.CreatedAt), FontSize = 12.5 }.Fg(Palette.OnSurfaceVariant));
        grid.Add(texts, 1, 0);
        grid.Add(new Label { Text = "›", FontSize = 22, VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnSurfaceVariant), 2, 0);

        var card = Widgets.Card(grid, pad: 12);
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await Shell.Current.GoToAsync($"person?id={p.Id}");
        card.GestureRecognizers.Add(tap);
        return card;
    }

    private static byte[]? TryBytes(string? b64)
    {
        if (string.IsNullOrEmpty(b64)) return null;
        try { return Convert.FromBase64String(b64); } catch { return null; }
    }

    private static string Initials(string name)
    {
        var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "?";
        if (parts.Length == 1) return parts[0][..1].ToUpperInvariant();
        return (parts[0][..1] + parts[^1][..1]).ToUpperInvariant();
    }

    private static string Ago(long ts)
    {
        var diff = DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeMilliseconds(ts);
        if (diff.TotalMinutes < 1) return "just now";
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} min ago";
        if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} h ago";
        if (diff.TotalDays < 30) return $"{(int)diff.TotalDays} d ago";
        return DateTimeOffset.FromUnixTimeMilliseconds(ts).ToString("yyyy-MM-dd");
    }

    private static async void Go() => await Shell.Current.GoToAsync("enroll");
}
