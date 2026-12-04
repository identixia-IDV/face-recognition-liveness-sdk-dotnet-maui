using Microsoft.Maui.Controls.Shapes;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Controls;

public enum Verdict { Pass, Fail, Unknown }

public static class Glyphs
{
    public static readonly Dictionary<string, string> Map = new()
    {
        ["overview"] = "🏠", ["people"] = "👥", ["identify"] = "🔎", ["lab"] = "🧪", ["settings"] = "⚙️",
        ["enroll"] = "➕", ["liveness"] = "📡", ["active"] = "🙂", ["analyze"] = "✨", ["compare"] = "🔀",
        ["tracker"] = "🎯", ["ipcamera"] = "📹", ["frame"] = "🔲", ["license"] = "🪪", ["about"] = "ℹ️",
        ["camera"] = "📷", ["gallery"] = "🖼️", ["delete"] = "🗑️", ["edit"] = "✏️", ["refresh"] = "🔄",
        ["match"] = "🔍", ["chevron"] = "›", ["lock"] = "🔒",
    };
    public static string Of(string name) => Map.TryGetValue(name, out var g) ? g : "•";
}

public static class Widgets
{
    public static (Color L, Color D) PillBg(Verdict v) => v switch
    {
        Verdict.Pass => Palette.SecondaryContainer,
        Verdict.Fail => Palette.ErrorContainer,
        _ => Palette.SurfaceHigh,
    };
    public static (Color L, Color D) PillFg(Verdict v) => v switch
    {
        Verdict.Pass => Palette.OnSecondaryContainer,
        Verdict.Fail => Palette.OnErrorContainer,
        _ => Palette.OnSurfaceVariant,
    };
    public static (Color L, Color D) Dot(Verdict v) => v switch
    {
        Verdict.Pass => Palette.Secondary,
        Verdict.Fail => Palette.ErrorC,
        _ => Palette.OnSurfaceVariant,
    };

    public static Label Eyebrow(string text) =>
        new Label { Text = text.ToUpperInvariant(), FontSize = 11.5, FontAttributes = FontAttributes.Bold, CharacterSpacing = 1.1 }
            .Fg(Palette.OnSurfaceVariant);

    public static Label Body(string text, double size = 14) =>
        new Label { Text = text, FontSize = size, LineHeight = 1.4 }.Fg(Palette.OnSurfaceVariant);

    public static Border Card(View content, (Color L, Color D)? bg = null, double pad = 18)
    {
        var b = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 20 },
            StrokeThickness = 1,
            Padding = pad,
            Content = content,
        }.Bg(bg ?? Palette.SurfaceLowest).Stroke(Palette.OutlineVariant);
        return b;
    }

    public static View SectionHeader(string title, string? eyebrow = null, string? subtitle = null, View? trailing = null)
    {
        var col = new VerticalStackLayout { Spacing = 6 };
        if (eyebrow != null) col.Add(Eyebrow(eyebrow));
        var titleLabel = new Label { Text = title, FontSize = 20, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface);
        if (trailing != null)
        {
            var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, VerticalOptions = LayoutOptions.Center };
            row.Add(titleLabel, 0, 0);
            row.Add(trailing, 1, 0);
            col.Add(row);
        }
        else col.Add(titleLabel);
        if (subtitle != null) col.Add(Body(subtitle));
        return col;
    }

    public static View MetricTile(string label, string value, string? caption = null)
    {
        var col = new VerticalStackLayout { Spacing = 2 };
        col.Add(Eyebrow(label));
        col.Add(new Label { Text = value, FontSize = 24, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        if (caption != null) col.Add(new Label { Text = caption, FontSize = 12 }.Fg(Palette.OnSurfaceVariant));
        return col;
    }

    public static Border StatusPill(string text, Verdict v)
    {
        var row = new HorizontalStackLayout { Spacing = 7, VerticalOptions = LayoutOptions.Center };
        row.Add(new Border { WidthRequest = 7, HeightRequest = 7, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 4 } }.Bg(Dot(v)));
        row.Add(new Label { Text = text, FontSize = 12.5, FontAttributes = FontAttributes.Bold }.Fg(PillFg(v)));
        return new Border { StrokeThickness = 0, Padding = new Thickness(11, 7), StrokeShape = new RoundRectangle { CornerRadius = 999 }, Content = row }.Bg(PillBg(v));
    }

    public static Border Tag(string text, string? glyph = null)
    {
        var row = new HorizontalStackLayout { Spacing = 5, VerticalOptions = LayoutOptions.Center };
        if (glyph != null) row.Add(new Label { Text = Glyphs.Of(glyph), FontSize = 12 });
        row.Add(new Label { Text = text, FontSize = 12.5, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurfaceVariant));
        return new Border { StrokeThickness = 0, Padding = new Thickness(11, 6), StrokeShape = new RoundRectangle { CornerRadius = 999 }, Content = row }.Bg(Palette.SurfaceHigh);
    }

    public static Border ActionRow(string glyph, string title, string body, Action onTap)
    {
        var icon = new Border
        {
            WidthRequest = 42, HeightRequest = 42, StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 14 },
            Content = new Label { Text = Glyphs.Of(glyph), FontSize = 20, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center },
        }.Bg(Palette.PrimaryContainer);

        var texts = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
        texts.Add(new Label { Text = title, FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        texts.Add(new Label { Text = body, FontSize = 13, LineHeight = 1.3 }.Fg(Palette.OnSurfaceVariant));

        var grid = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) },
            ColumnSpacing = 13, VerticalOptions = LayoutOptions.Center,
        };
        grid.Add(icon, 0, 0);
        grid.Add(texts, 1, 0);
        grid.Add(new Label { Text = "›", FontSize = 22, VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnSurfaceVariant), 2, 0);

        var card = Card(grid, pad: 14);
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => onTap();
        card.GestureRecognizers.Add(tap);
        return card;
    }

    public static Border VerdictBanner(Verdict v, string title, string? detail = null)
    {
        var mark = v switch { Verdict.Pass => "✓", Verdict.Fail => "✕", _ => "?" };
        var texts = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
        texts.Add(new Label { Text = title, FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(PillFg(v)));
        if (detail != null) texts.Add(new Label { Text = detail, FontSize = 12.5 }.Fg(PillFg(v)));
        var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 14, VerticalOptions = LayoutOptions.Center };
        grid.Add(new Label { Text = mark, FontSize = 26, FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center }.Fg(Dot(v)), 0, 0);
        grid.Add(texts, 1, 0);
        return new Border { StrokeThickness = 0, Padding = 16, StrokeShape = new RoundRectangle { CornerRadius = 20 }, Content = grid }.Bg(PillBg(v));
    }

    public static View KvRow(string label, string value)
    {
        var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 16, Padding = new Thickness(0, 7) };
        grid.Add(new Label { Text = label, FontSize = 14 }.Fg(Palette.OnSurfaceVariant), 0, 0);
        grid.Add(new Label { Text = value, FontSize = 14, FontAttributes = FontAttributes.Bold, HorizontalTextAlignment = TextAlignment.End }.Fg(Palette.OnSurface), 1, 0);
        return grid;
    }

    public static Button PrimaryButton(string text, Action onClick, string? glyph = null, bool outlined = false, bool danger = false)
    {
        var baseColor = danger ? Palette.ErrorC : Palette.Primary;
        var btn = new Button
        {
            Text = glyph != null ? $"{Glyphs.Of(glyph)}  {text}" : text,
            FontSize = 15, FontAttributes = FontAttributes.Bold,
            CornerRadius = 14, HeightRequest = 50, Padding = new Thickness(18, 0),
        };
        if (outlined)
        {
            btn.SetAppThemeColor(Button.BackgroundColorProperty, Colors.Transparent, Colors.Transparent);
            btn.SetAppThemeColor(Button.TextColorProperty, baseColor.L, baseColor.D);
            btn.SetAppThemeColor(Button.BorderColorProperty, Palette.Outline.L, Palette.Outline.D);
            btn.BorderWidth = 1;
        }
        else
        {
            btn.SetAppThemeColor(Button.BackgroundColorProperty, baseColor.L, baseColor.D);
            btn.SetAppThemeColor(Button.TextColorProperty, (danger ? Palette.OnPrimary.L : Palette.OnPrimary.L), (danger ? Palette.OnPrimary.D : Palette.OnPrimary.D));
        }
        btn.Clicked += (_, _) => onClick();
        return btn;
    }
}
