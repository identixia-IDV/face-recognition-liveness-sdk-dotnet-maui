using Identixia.FaceSdk;
using Microsoft.Extensions.Logging;

namespace FaceSdkDemo;

public static class MauiProgram
{
    /// <summary>Replace with a license issued for com.identixia.facesdk.demo, or set via Settings.</summary>
    public const string DemoLicensePlaceholder = "PASTE_YOUR_IDENTIXIA_FACE_SDK_LICENSE_HERE";

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        // Kick off engine init on a background task; Settings can re-init with a real key.
        _ = Task.Run(async () =>
        {
            try
            {
                await IdentixiaFaceSdk.InitializeAsync(DemoLicensePlaceholder).ConfigureAwait(false);
            }
            catch
            {
                // License / native link failures surface in Overview / Settings status.
            }
        });

        return app;
    }
}
