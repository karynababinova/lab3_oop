using System.Text.Json;
using StudentParliamentJSON.Models;

namespace StudentParliamentJSON.Services;

public class JsonService
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public List<ParliamentMember> Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<ParliamentMember>>(json, _options) ?? new();
    }

    public void Save(string path, List<ParliamentMember> data)
    {
        var json = JsonSerializer.Serialize(data, _options);
        File.WriteAllText(path, json);
    }
}