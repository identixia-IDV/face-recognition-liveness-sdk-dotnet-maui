using CommunityToolkit.Maui;
using FaceSdkDemo.State;
using Microsoft.Extensions.Logging;

namespace FaceSdkDemo;

public static class MauiProgram
{
    /// <summary>Same evaluation keys as the native Android / iOS New_APPs demos.</summary>
    public const string DemoLicenseAndroid =
        "pyyR2AEC1ukKXHPvFEJc7n3XQTxu7i15UMa0Gg65MyMORIwAAAAxVI/cg+5mpfT3l2VNs2wtpMKEmIu+" +
        "+Rly0Bym00AyS2NZCQnPaRLaCpgOy1ziXXohzz3JsNBJIXSl4kpdOiOo9v/Uxby6dr5WIeH9rVNBLnwo" +
        "UPpT0Xms40X1PvqGC5SUdrGE74IbBdL/z+ZXfE4SZBLjcwD0IxRhYn0inmQTyg3PhN+D5vXgeIZ78GcA" +
        "MGUCMBP9GZMSPInn9VidjWcnHcadmzJFoBaDExwLZzgRTbFShIN0Tz+IaI9tDhcLRzVDVgIxAKHjXdR2" +
        "cVMPvq/loBKsXP/IrzS2PhaT7S4R7hCIDhcencff0Cj/fWUsgp7pbg2Tjg==";

    public const string DemoLicenseIos =
        "pyyR2AEC8FEeNzFBB98WBhqRqvWToDd3HHD2PoSetIJm1GIAAAAI7o/3Ewucd4XKy67lRTA91mRVI3cp" +
        "ix4BUUq/YrYoZQ22YiGAsS0yKHzb4MECyreKYYMoXILO5rIUuLgZUMbXEgXcz1JJVhZGr7QCwx6xYPQ9" +
        "anomyEWBa+rDmm/uUYdblGYAMGQCMHGW+tFv3f7YoOvCwjJTClDImYQeH7g2RGe8JSl3mn7ZctySxoQL" +
        "6l8wRwI0kQZ5MgIwclpcMP4qe6VeDr/3AiGiSgb9Jn0X9kXf+S52H7if5cR5zHnN0cQ7P98JOgIFBZhe";

#if IOS
    public const string DemoLicensePlaceholder = DemoLicenseIos;
#else
    public const string DemoLicensePlaceholder = DemoLicenseAndroid;
#endif

    private const string Placeholder = "PASTE_YOUR_IDENTIXIA_FACE_SDK_LICENSE_HERE";

    /// <summary>
    /// Prefer a stored custom key, but never keep a placeholder or the other
    /// platform's demo key (those leave the engine unlicensed and UI actions dead).
    /// </summary>
    public static string ResolveBootstrapLicense(string? saved)
    {
        var s = (saved ?? "").Trim();
        if (string.IsNullOrEmpty(s) || s == Placeholder) return DemoLicensePlaceholder;
        if (s == DemoLicenseAndroid || s == DemoLicenseIos) return DemoLicensePlaceholder;
        return s;
    }

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkitCamera()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        // Load settings/roster and start the engine; status surfaces in Overview / Settings.
        _ = Task.Run(() => AppState.Current.BootstrapAsync(DemoLicensePlaceholder));

        return app;
    }
}
