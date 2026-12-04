using FaceSdkDemo.Pages;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Detail routes pushed on top of the tabs.
        Routing.RegisterRoute("enroll", typeof(EnrollPage));
        Routing.RegisterRoute("person", typeof(PersonPage));
        Routing.RegisterRoute("compare", typeof(ComparePage));
        Routing.RegisterRoute("analyze", typeof(AnalyzePage));
        Routing.RegisterRoute("liveness", typeof(LivenessPage));
        Routing.RegisterRoute("active", typeof(ActiveLivenessPage));
        Routing.RegisterRoute("tracker", typeof(TrackerPage));
        Routing.RegisterRoute("ipcamera", typeof(IpCameraPage));
        Routing.RegisterRoute("frame", typeof(FramePage));
        Routing.RegisterRoute("license", typeof(LicensePage));
        Routing.RegisterRoute("about", typeof(AboutPage));

        this.SetAppThemeColor(Shell.BackgroundColorProperty, Palette.Surface.L, Palette.Surface.D);
        this.SetAppThemeColor(Shell.TabBarBackgroundColorProperty, Palette.SurfaceLow.L, Palette.SurfaceLow.D);
        this.SetAppThemeColor(Shell.TabBarTitleColorProperty, Palette.Primary.L, Palette.Primary.D);
        this.SetAppThemeColor(Shell.TabBarUnselectedColorProperty, Palette.OnSurfaceVariant.L, Palette.OnSurfaceVariant.D);
        this.SetAppThemeColor(Shell.ForegroundColorProperty, Palette.OnSurface.L, Palette.OnSurface.D);
        this.SetAppThemeColor(Shell.TitleColorProperty, Palette.OnSurface.L, Palette.OnSurface.D);
    }
}
