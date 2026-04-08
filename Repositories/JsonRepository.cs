using System.Text.Json;

namespace OrderManagerConsole.Repositories;

public static class JsonRepository
{
    public static void Sauvegarder<T>(string fichier, List<T> data)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(fichier, json);
    }

    public static List<T> Charger<T>(string fichier)
    {
        if (!File.Exists(fichier)) return new List<T>();
        var json = File.ReadAllText(fichier);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }
}