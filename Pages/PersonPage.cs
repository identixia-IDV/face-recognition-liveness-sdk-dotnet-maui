using FaceSdkDemo.Controls;
using FaceSdkDemo.State;
using FaceSdkDemo.Theme;

namespace FaceSdkDemo.Pages;

public sealed class PersonPage : DetailPage, IQueryAttributable
{
    private string _id = "";

    public PersonPage() : base("Person") { }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _id = query.TryGetValue("id", out var v) ? v?.ToString() ?? "" : "";
        Build();
    }

    private void Build()
    {
        Body.Children.Clear();
        var p = AppState.Current.PersonById(_id);
        if (p == null)
        {
            Body.Add(new Label { Text = "This person is no longer in the roster." }.Fg(Palette.OnSurfaceVariant));
            return;
        }
        Title = string.IsNullOrEmpty(p.Name) ? "Person" : p.Name;

        var preview = new ImageFrameView("No photo stored", 260);
        preview.SetBytes(TryBytes(p.Image));
        Body.Add(preview);

        var col = new VerticalStackLayout { Spacing = 0 };
        col.Add(Widgets.SectionHeader("Enrollment", "Template"));
        col.Add(Widgets.KvRow("Name", p.Name));
        col.Add(Widgets.KvRow("Template size", $"{p.Template.Length} B (base64)"));
        col.Add(Widgets.KvRow("Enrolled", DateTimeOffset.FromUnixTimeMilliseconds(p.CreatedAt).ToString("yyyy-MM-dd")));
        Body.Add(Widgets.Card(col));

        var rename = Widgets.PrimaryButton("Rename", Rename, "edit", outlined: true);
        Body.Add(rename);
        var remove = Widgets.PrimaryButton("Remove from roster", Remove, "delete", outlined: true, danger: true);
        Body.Add(remove);
    }

    private async void Rename()
    {
        var p = AppState.Current.PersonById(_id);
        if (p == null) return;
        var name = await DisplayPromptAsync("Rename", "Name", initialValue: p.Name);
        if (!string.IsNullOrWhiteSpace(name)) { AppState.Current.RenamePerson(_id, name.Trim()); Build(); }
    }

    private async void Remove()
    {
        var p = AppState.Current.PersonById(_id);
        if (p == null) return;
        if (await DisplayAlert($"Remove {p.Name}?", "This deletes the enrolled template from this device.", "Remove", "Cancel"))
        {
            AppState.Current.RemovePerson(_id);
            await Shell.Current.GoToAsync("..");
        }
    }

    private static byte[]? TryBytes(string? b64)
    {
        if (string.IsNullOrEmpty(b64)) return null;
        try { return Convert.FromBase64String(b64); } catch { return null; }
    }
}
