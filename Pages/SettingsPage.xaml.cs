using Identixia.FaceSdk;

namespace FaceSdkDemo.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await RefreshAsync();
    }

    async void OnRefresh(object? sender, EventArgs e) => await RefreshAsync();

    async Task RefreshAsync()
    {
        var mc = await IdentixiaFaceSdk.GetMachineCodeAsync();
        MachineCodeLabel.Text = string.IsNullOrEmpty(mc) ? "Machine code (link native SDK)" : $"Machine code: {mc}";
    }
}