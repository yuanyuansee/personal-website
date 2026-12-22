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

    public List<Entry> Load(string section)
    {
        var filePath = Path.Combine(_dataFolder, $"{section}.json");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Data file not found: {filePath}");
        }

        var jsonData = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<Entry>>(jsonData) ?? new List<Entry>();
    }


}