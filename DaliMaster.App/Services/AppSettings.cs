using System.IO;
using System.Globalization;
using System.Text.Json;

namespace DaliMaster.App.Services;

public sealed class AppSettings
{
    public string Theme { get; set; } = "auto";       
    public string Language { get; set; } = DefaultLang();

    private static string Path0()
    {
        var dir = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DaliMaster");
        Directory.CreateDirectory(dir);
        return System.IO.Path.Combine(dir, "settings.json");
    }

    private static string DefaultLang()
        => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "it";

    public static AppSettings Load()
    {
        try
        {
            var p = Path0();
            if (File.Exists(p))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(p)) ?? new AppSettings();
        }
        catch { /* default */ }
        return new AppSettings();
    }

    public void Save()
    {
        try { File.WriteAllText(Path0(), JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true })); }
        catch { /* best effort */ }
    }
}
