using Identixia.FaceSdk;

namespace FaceLxDemo.Pages;

public partial class OverviewPage : ContentPage
{
    public OverviewPage()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            var status = await IdentixiaFaceSdk.GetStatusAsync();
            StatusLabel.Text = status.TryGetValue("describe", out var d)
                ? d?.ToString()
                : "Engine status";
        };
    }
}