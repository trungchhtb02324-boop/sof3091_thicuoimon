using System.Text.Json;

namespace SauceDemo.Automation.Configuration;

public sealed class AppSettings
{
    public string BaseUrl { get; init; } = "https://www.saucedemo.com/";
    public string Browser { get; init; } = "Chrome";
    public int TimeoutSeconds { get; init; } = 60;
    public bool Headless { get; init; } = true;
    public string WindowSize { get; init; } = "1440,900";

    public static AppSettings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Cannot find appsettings.json.", path);
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppSettings>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("appsettings.json is invalid.");
    }
}
