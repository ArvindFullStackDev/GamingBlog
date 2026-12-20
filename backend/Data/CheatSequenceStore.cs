using System.Text.Json;

namespace GamingBlog.Api.Data;

/// <summary>
/// Reads cheat-game sequence numbers from Data/cheat-sequences.json on every request.
/// Edit that file while the API is running; the next API call uses the new order.
/// </summary>
public static class CheatSequenceStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IReadOnlyDictionary<int, int> Load()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "cheat-sequences.json");

        if (!File.Exists(path))
        {
            path = Path.Combine(AppContext.BaseDirectory, "Data", "cheat-sequences.json");
        }

        if (!File.Exists(path))
        {
            return new Dictionary<int, int>();
        }

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json, Options)
                   ?? new Dictionary<int, int>();
        }
        catch (JsonException)
        {
            // Keep serving with seed defaults if the file is temporarily invalid.
            return new Dictionary<int, int>();
        }
        catch (IOException)
        {
            // File may be locked while someone is saving it.
            return new Dictionary<int, int>();
        }
    }
}
