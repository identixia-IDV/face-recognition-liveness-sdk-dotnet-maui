using System.Text.Json;
using Identixia.FaceSdk;

namespace FaceSdkDemo.State;

/// <summary>App-wide state: engine health, license, settings and the enrolled roster.</summary>
public sealed class AppState
{
    public static AppState Current { get; } = new();
    private AppState() { }

    public event Action? Changed;
    private void Notify() => MainThread.BeginInvokeOnMainThread(() => Changed?.Invoke());

    public EngineStatus Status { get; private set; } = EngineStatus.NotInitialized;
    public string LastError { get; private set; } = "";
    public License? License { get; private set; }
    public Capabilities? Capabilities { get; private set; }
    public VersionInfo? Version { get; private set; }
    public string MachineCode { get; private set; } = "";
    public AppSettings Settings { get; private set; } = new();
    public List<Person> People { get; private set; } = new();

    private const string SettingsKey = "facesdk.settings";
    private const string PeopleKey = "facesdk.people";

    public async Task BootstrapAsync(string fallbackLicense)
    {
        LoadSettings();
        LoadPeople();
        var preferred = MauiProgram.ResolveBootstrapLicense(Settings.LicenseKey);
        if (preferred != Settings.LicenseKey)
            SaveSettings(Settings with { LicenseKey = preferred });
        await StartEngineAsync(preferred);
        var ok = Status == EngineStatus.Ready && License?.Licensed == true;
        if (!ok && preferred != fallbackLicense)
        {
            SaveSettings(Settings with { LicenseKey = fallbackLicense });
            try { await IdentixiaFaceSdk.CloseAsync(); } catch { /* */ }
            await StartEngineAsync(fallbackLicense);
        }
    }

    private async Task StartEngineAsync(string key)
    {
        Status = EngineStatus.Initializing;
        Notify();
        try { await IdentixiaFaceSdk.InitializeAsync(key); } catch { /* status refresh reports */ }
        await RefreshEngineAsync();
    }

    public async Task RefreshEngineAsync()
    {
        try
        {
            var s = Coerce.Dict(await IdentixiaFaceSdk.GetStatusAsync());
            Status = Coerce.Status(Coerce.Str(Coerce.Get(s, "status", "name"), "NOT_INITIALIZED"));
            LastError = Coerce.Str(Coerce.Get(s, "lastError"));
        }
        catch (Exception e) { Status = EngineStatus.Error; LastError = e.Message; }
        try { License = Coerce.ParseLicense(Coerce.Dict(await IdentixiaFaceSdk.GetLicenseAsync())); } catch { /* */ }
        try { Capabilities = Coerce.ParseCaps(Coerce.Dict(await IdentixiaFaceSdk.GetCapabilitiesAsync())); } catch { /* */ }
        try { Version = Coerce.ParseVersion(Coerce.Dict(await IdentixiaFaceSdk.GetVersionInfoAsync())); } catch { /* */ }
        try { MachineCode = await IdentixiaFaceSdk.GetMachineCodeAsync(); } catch { /* */ }
        Notify();
    }

    public async Task ApplyLicenseAsync(string key)
    {
        SaveSettings(Settings with { LicenseKey = key });
        try { await IdentixiaFaceSdk.CloseAsync(); } catch { /* */ }
        await StartEngineAsync(key);
    }

    public void SetMatchThreshold(double v) => SaveSettings(Settings with { MatchThreshold = v });
    public void SetLivenessThreshold(double v) => SaveSettings(Settings with { LivenessThreshold = v });

    public void AddPerson(Person p) { People.Insert(0, p); SavePeople(); Notify(); }
    public void RemovePerson(string id) { People.RemoveAll(x => x.Id == id); SavePeople(); Notify(); }
    public void RenamePerson(string id, string name) { var p = PersonById(id); if (p != null) { p.Name = name; SavePeople(); Notify(); } }
    public Person? PersonById(string id) => People.FirstOrDefault(x => x.Id == id);

    // ---- persistence ----
    private void LoadSettings()
    {
        try
        {
            var raw = Preferences.Get(SettingsKey, "");
            if (!string.IsNullOrEmpty(raw)) Settings = JsonSerializer.Deserialize<AppSettings>(raw) ?? new();
        }
        catch { Settings = new(); }
    }
    private void SaveSettings(AppSettings s)
    {
        Settings = s;
        try { Preferences.Set(SettingsKey, JsonSerializer.Serialize(s)); } catch { /* */ }
        Notify();
    }
    private void LoadPeople()
    {
        try
        {
            var raw = Preferences.Get(PeopleKey, "");
            if (!string.IsNullOrEmpty(raw)) People = JsonSerializer.Deserialize<List<Person>>(raw) ?? new();
        }
        catch { People = new(); }
    }
    private void SavePeople()
    {
        try { Preferences.Set(PeopleKey, JsonSerializer.Serialize(People)); } catch { /* */ }
    }
}
