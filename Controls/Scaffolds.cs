using Microsoft.Maui.Controls.Shapes;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Controls;

/// <summary>Top-level tab page: large inline header, then scrolling content.</summary>
public abstract class TabPage : ContentPage
{
    protected readonly VerticalStackLayout Body = new() { Spacing = 14, Padding = new Thickness(20, 22, 20, 40) };

    protected TabPage(string eyebrow, string title, string? subtitle = null, View? leading = null)
    {
        Shell.SetNavBarIsVisible(this, false);
        this.Bg(Palette.Surface);

        var header = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(20, 18, 20, 0) };
        if (leading != null) header.Add(leading);
        header.Add(new Label { Text = eyebrow.ToUpperInvariant(), FontSize = 11.5, FontAttributes = FontAttributes.Bold, CharacterSpacing = 1.1 }.Fg(Palette.Primary));
        header.Add(new Label { Text = title, FontSize = 28, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface));
        if (subtitle != null) header.Add(new Label { Text = subtitle, FontSize = 14, LineHeight = 1.4 }.Fg(Palette.OnSurfaceVariant));

        var outer = new VerticalStackLayout();
        outer.Add(header);
        outer.Add(Body);
        Content = new ScrollView { Content = outer };
    }
}

/// <summary>Pushed detail page: Shell back button + title, scrolling body, optional footer bar.</summary>
public abstract class DetailPage : ContentPage
{
    protected readonly VerticalStackLayout Body = new() { Spacing = 14, Padding = new Thickness(20, 12, 20, 32) };
    private readonly Grid _root;

    protected DetailPage(string title, string? subtitle = null)
    {
        Title = title;
        this.Bg(Palette.Surface);
        if (subtitle != null) Body.Add(new Label { Text = subtitle, FontSize = 14, LineHeight = 1.4 }.Fg(Palette.OnSurfaceVariant));

        _root = new Grid { RowDefinitions = { new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto) } };
        _root.Add(new ScrollView { Content = Body }, 0, 0);
        Content = _root;
    }

    protected void SetBottomBar(View bar)
    {
        var wrap = new VerticalStackLayout { Padding = new Thickness(20, 10, 20, 14) }.Bg(Palette.Surface);
        wrap.Add(bar);
        _root.Add(wrap, 0, 1);
    }
}

/// <summary>Rounded image preview with a placeholder empty state.</summary>
public sealed class ImageFrameView : Border
{
    private readonly Image _image = new() { Aspect = Aspect.AspectFill };
    private readonly Label _placeholder;

    public ImageFrameView(string placeholder = "No image", double height = 220)
    {
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle { CornerRadius = 20 };
        HeightRequest = height;
        this.Bg(Palette.SurfaceHigh);
        _placeholder = new Label { Text = placeholder, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnSurfaceVariant);
        Content = new Grid { Children = { _image, _placeholder } };
        _image.IsVisible = false;
    }

    public void SetBytes(byte[]? bytes)
    {
        if (bytes == null || bytes.Length == 0)
        {
            _image.IsVisible = false;
            _placeholder.IsVisible = true;
            return;
        }
        _image.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
        _image.IsVisible = true;
        _placeholder.IsVisible = false;
    }
}

/// <summary>A −/+ threshold stepper with a value readout and a fill bar.</summary>
public sealed class StepperView : ContentView
{
    private readonly Label _value;
    private readonly BoxView _fill;
    private readonly Grid _track;
    private readonly double _min, _max, _step;
    private double _current;
    private readonly Action<double> _onChange;

    public StepperView(string label, double value, double min, double max, Action<double> onChange, double step = 0.01)
    {
        _min = min; _max = max; _step = step; _current = value; _onChange = onChange;

        _value = new Label { Text = value.ToString("0.00"), FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.Primary);
        var top = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        top.Add(new Label { Text = label, FontSize = 16, FontAttributes = FontAttributes.Bold }.Fg(Palette.OnSurface), 0, 0);
        top.Add(_value, 1, 0);

        _fill = new BoxView { HeightRequest = 6, CornerRadius = 3, HorizontalOptions = LayoutOptions.Start }.Bg(Palette.Primary);
        _track = new Grid { HeightRequest = 6 };
        _track.Add(new BoxView { HeightRequest = 6, CornerRadius = 3 }.Bg(Palette.SurfaceHighest));
        _track.Add(_fill);
        _track.SizeChanged += (_, _) => UpdateFill();

        var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 12, VerticalOptions = LayoutOptions.Center };
        row.Add(RoundBtn("–", () => Change(-_step)), 0, 0);
        row.Add(_track, 1, 0);
        row.Add(RoundBtn("+", () => Change(_step)), 2, 0);

        Content = new VerticalStackLayout { Spacing = 10, Children = { top, row } };
    }

    private void Change(double delta)
    {
        _current = Math.Clamp(Math.Round((_current + delta) * 100) / 100, _min, _max);
        _value.Text = _current.ToString("0.00");
        UpdateFill();
        _onChange(_current);
    }

    private void UpdateFill()
    {
        if (_track.Width <= 0) return;
        var pct = Math.Clamp((_current - _min) / (_max - _min), 0, 1);
        _fill.WidthRequest = _track.Width * pct;
    }

    private Border RoundBtn(string glyph, Action onTap)
    {
        var b = new Border
        {
            WidthRequest = 36, HeightRequest = 36, StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 18 },
            Content = new Label { Text = glyph, FontSize = 20, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center }.Fg(Palette.OnSurface),
        }.Stroke(Palette.Outline);
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => onTap();
        b.GestureRecognizers.Add(tap);
        return b;
    }
}
