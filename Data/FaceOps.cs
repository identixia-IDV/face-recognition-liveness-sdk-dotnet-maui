using System.Text.Json;
using Identixia.FaceSdk;
using FaceSdkDemo.State;

namespace FaceSdkDemo.Data;

public sealed record Candidate(string SubjectId, string Tag, double Similarity);

public static class FaceOps
{
    public static string DetectOptions(bool pose = false, bool demographics = false, bool expression = false,
        bool quality = false, bool landmarks = false, bool liveness = false) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["wantPose"] = pose,
            ["wantDemographics"] = demographics,
            ["wantExpression"] = expression,
            ["wantQuality"] = quality,
            ["wantLandmarks"] = landmarks,
            ["wantLiveness"] = liveness,
        });

    public static string GalleryJson(IEnumerable<Person> people) =>
        JsonSerializer.Serialize(people.Select(p => new { subjectId = p.Id, tag = p.Name, templates = new[] { p.Template } }));

    public static async Task<List<Candidate>> IdentifyAsync(string probeBase64, List<Person> people, double matchThreshold, int maxCandidates = 5)
    {
        if (people.Count == 0) return new();
        var res = Coerce.Dict(await IdentixiaFaceSdk.IdentifyAsync(probeBase64, GalleryJson(people), (float)matchThreshold, maxCandidates));
        var list = new List<Candidate>();
        if (Coerce.Get(res, "candidates") is System.Collections.IEnumerable en and not string)
        {
            foreach (var e in en)
            {
                var m = Coerce.Dict(e);
                list.Add(new Candidate(
                    Coerce.Str(Coerce.Get(m, "subjectId", "id")),
                    Coerce.Str(Coerce.Get(m, "tag", "name")),
                    Coerce.Num(Coerce.Get(m, "similarity", "score"))));
            }
        }
        return list;
    }
}
