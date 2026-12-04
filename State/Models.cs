using System.Globalization;

namespace FaceSdkDemo.State;

public sealed class Person
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Template { get; set; } = "";
    public string? Image { get; set; } // base64
    public long CreatedAt { get; set; }
}

public sealed record AppSettings(double MatchThreshold = 0.80, double LivenessThreshold = 0.50, string LicenseKey = "");

public enum EngineStatus { NotInitialized, Initializing, Ready, Error, Closed }

public sealed record License(bool Licensed, int Level, string LevelName, bool Recognition, bool Liveness, string Label);
public sealed record Capabilities(bool Detection, bool Recognition, bool PassiveLiveness, bool Tracking, bool ActiveLiveness);
public sealed record VersionInfo(string SdkVersion, string ModelId, int TemplateFormatVersion, int TemplateSizeBytes);

public sealed record FaceObservation(
    double Left, double Top, double Right, double Bottom,
    double DetectionConfidence, double? Yaw, double? Pitch, double? Roll,
    int Age, string GenderLabel, double? LivenessScore, double? QualityScore, int LandmarkCount);

/// <summary>Coercion over the binder's <c>IDictionary&lt;string, object?&gt;</c> / <c>object?</c> results.</summary>
public static class Coerce
{
    public static IDictionary<string, object?> Dict(object? o)
    {
        if (o is IDictionary<string, object?> d) return d;
        return new Dictionary<string, object?>();
    }

    public static double Num(object? o, double def = 0)
    {
        switch (o)
        {
            case null: return def;
            case double d: return d;
            case float f: return f;
            case int i: return i;
            case long l: return l;
            case bool b: return b ? 1 : 0;
            case string s when double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v): return v;
            default:
                try { return Convert.ToDouble(o, CultureInfo.InvariantCulture); } catch { return def; }
        }
    }

    public static double? OptNum(object? o) => o == null ? null : Num(o);
    public static bool Bool(object? o) => o is bool b && b;
    public static string Str(object? o, string def = "") => o?.ToString() ?? def;

    public static object? Get(IDictionary<string, object?> d, params string[] keys)
    {
        foreach (var k in keys)
            if (d.TryGetValue(k, out var v) && v != null) return v;
        return null;
    }

    public static EngineStatus Status(string raw) => raw.ToUpperInvariant() switch
    {
        "READY" => EngineStatus.Ready,
        "INITIALIZING" or "STARTING" => EngineStatus.Initializing,
        "ERROR" or "FAILED" => EngineStatus.Error,
        "CLOSED" => EngineStatus.Closed,
        _ => EngineStatus.NotInitialized,
    };

    public static string StatusLabel(EngineStatus s) => s switch
    {
        EngineStatus.Ready => "Engine ready",
        EngineStatus.Initializing => "Starting the engine…",
        EngineStatus.Error => "Engine error",
        EngineStatus.Closed => "Engine closed",
        _ => "Not initialized",
    };

    public static License ParseLicense(IDictionary<string, object?> j) => new(
        Bool(Get(j, "licensed")), (int)Num(Get(j, "level")), Str(Get(j, "levelName")),
        Bool(Get(j, "recognition")), Bool(Get(j, "liveness")), Str(Get(j, "label", "summary")));

    public static Capabilities ParseCaps(IDictionary<string, object?> j) => new(
        Get(j, "detection") is not bool det || det, Bool(Get(j, "recognition")),
        Bool(Get(j, "passiveLiveness")), Bool(Get(j, "tracking")), Bool(Get(j, "activeLiveness")));

    public static VersionInfo ParseVersion(IDictionary<string, object?> j) => new(
        Str(Get(j, "sdkVersion")), Str(Get(j, "modelId")),
        (int)Num(Get(j, "templateFormatVersion")), (int)Num(Get(j, "templateSizeBytes")));

    public static FaceObservation ParseFace(IDictionary<string, object?> j)
    {
        var b = Dict(Get(j, "bounds"));
        int lm = Get(j, "landmarks") is System.Collections.IList list ? list.Count : 0;
        return new FaceObservation(
            Num(Get(b, "left")), Num(Get(b, "top")), Num(Get(b, "right")), Num(Get(b, "bottom")),
            Num(Get(j, "detectionConfidence")), OptNum(Get(j, "yaw")), OptNum(Get(j, "pitch")), OptNum(Get(j, "roll")),
            Get(j, "age") is { } a ? (int)Num(a, -1) : -1, Str(Get(j, "genderLabel")),
            OptNum(Get(j, "livenessScore")), OptNum(Get(j, "qualityScore")), lm);
    }

    public static List<FaceObservation> ParseFaces(object? raw)
    {
        var result = new List<FaceObservation>();
        if (raw is System.Collections.IEnumerable en and not string)
        {
            foreach (var e in en) result.Add(ParseFace(Dict(e)));
            return result;
        }
        var d = Dict(raw);
        if (Get(d, "faces") is System.Collections.IEnumerable fen)
            foreach (var e in fen) result.Add(ParseFace(Dict(e)));
        return result;
    }
}
