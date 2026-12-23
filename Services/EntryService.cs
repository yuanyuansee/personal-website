using System.Text.Json;
using PersonalSite.Models;

namespace PersonalSite.Services;

public class EntryService
{
    private readonly string _dataFolder;

    public EntryService(IWebHostEnvironment env)
    {
        _dataFolder = Path.Combine(env.ContentRootPath, "Data");
    }

    public List<T> Load<T>(string section)
    {
        var filePath = Path.Combine(_dataFolder, $"{section}.json");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Data file not found: {filePath}");
        }

        var jsonData = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<T>>(jsonData) ?? new List<T>();
    }


}