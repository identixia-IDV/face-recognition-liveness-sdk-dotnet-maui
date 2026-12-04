namespace FaceSdkDemo.Data;

/// <summary>Capture or pick a still via MAUI MediaPicker and return base64 bytes.</summary>
public static class PhotoService
{
    public static Task<PickedImage?> CaptureAsync() => PickAsync(true);
    public static Task<PickedImage?> PickAsync() => PickAsync(false);

    private static async Task<PickedImage?> PickAsync(bool capture)
    {
        try
        {
            FileResult? file = capture
                ? await MediaPicker.Default.CapturePhotoAsync()
                : await MediaPicker.Default.PickPhotoAsync();
            if (file == null) return null;
            await using var stream = await file.OpenReadAsync();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            var bytes = ms.ToArray();
            return new PickedImage(bytes, Convert.ToBase64String(bytes));
        }
        catch
        {
            return null;
        }
    }
}

public sealed record PickedImage(byte[] Bytes, string Base64);
