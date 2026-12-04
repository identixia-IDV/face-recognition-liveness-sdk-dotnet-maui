namespace FaceSdkDemo.Theme;

/// <summary>
/// Identixia design tokens (light / dark pairs) matching the native facesdk-ui
/// look used across the Flutter / RN / Ionic apps. Applied via AppTheme helpers
/// so colours follow the system light/dark setting live.
/// </summary>
public static class Palette
{
    private static Color C(string hex) => Color.FromArgb(hex);

    public static readonly (Color L, Color D) Brand = (C("#2456EE"), C("#A9C0FF"));
    public static readonly (Color L, Color D) Primary = (C("#2456EE"), C("#A9C0FF"));
    public static readonly (Color L, Color D) OnPrimary = (C("#FFFFFF"), C("#092466"));
    public static readonly (Color L, Color D) PrimaryContainer = (C("#DDE6FF"), C("#1B3C9E"));
    public static readonly (Color L, Color D) OnPrimaryContainer = (C("#0A2A7A"), C("#DCE6FF"));
    public static readonly (Color L, Color D) Secondary = (C("#1E9E6A"), C("#6FD3A6"));
    public static readonly (Color L, Color D) SecondaryContainer = (C("#CFF3E2"), C("#0F5236"));
    public static readonly (Color L, Color D) OnSecondaryContainer = (C("#0A3D28"), C("#CFF3E2"));
    public static readonly (Color L, Color D) ErrorC = (C("#C0362C"), C("#FFB4A9"));
    public static readonly (Color L, Color D) ErrorContainer = (C("#FBE0DC"), C("#7A241C"));
    public static readonly (Color L, Color D) OnErrorContainer = (C("#5A140E"), C("#FBE0DC"));
    public static readonly (Color L, Color D) Surface = (C("#FAFAF7"), C("#101815"));
    public static readonly (Color L, Color D) SurfaceLowest = (C("#FFFFFF"), C("#0B120F"));
    public static readonly (Color L, Color D) SurfaceLow = (C("#F3F3EE"), C("#161E1A"));
    public static readonly (Color L, Color D) SurfaceHigh = (C("#E6E6DF"), C("#212B26"));
    public static readonly (Color L, Color D) SurfaceHighest = (C("#E0E0D9"), C("#2A352F"));
    public static readonly (Color L, Color D) OnSurface = (C("#141A22"), C("#E6EAE8"));
    public static readonly (Color L, Color D) OnSurfaceVariant = (C("#5A6472"), C("#A8B2AE"));
    public static readonly (Color L, Color D) OutlineVariant = (C("#E2E4E2"), C("#2A332E"));
    public static readonly (Color L, Color D) Outline = (C("#C3C7CE"), C("#3A443F"));
}

/// <summary>Theme-aware helpers for applying token colours to C# controls.</summary>
public static class ThemeExtensions
{
    public static T Bg<T>(this T v, (Color L, Color D) c) where T : VisualElement
    {
        v.SetAppThemeColor(VisualElement.BackgroundColorProperty, c.L, c.D);
        return v;
    }

    public static Label Fg(this Label l, (Color L, Color D) c)
    {
        l.SetAppThemeColor(Label.TextColorProperty, c.L, c.D);
        return l;
    }

    public static Border Stroke(this Border b, (Color L, Color D) c)
    {
        b.SetAppTheme(Border.StrokeProperty, new SolidColorBrush(c.L), new SolidColorBrush(c.D));
        return b;
    }

    public static Entry Fg(this Entry e, (Color L, Color D) c)
    {
        e.SetAppThemeColor(Entry.TextColorProperty, c.L, c.D);
        return e;
    }

    public static Editor Fg(this Editor e, (Color L, Color D) c)
    {
        e.SetAppThemeColor(Editor.TextColorProperty, c.L, c.D);
        return e;
    }

    public static Color Now(this (Color L, Color D) c) =>
        Application.Current?.RequestedTheme == AppTheme.Dark ? c.D : c.L;
}
