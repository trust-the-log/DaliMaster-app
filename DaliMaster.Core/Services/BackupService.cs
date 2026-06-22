using System.Text.Json;
using DaliMaster.Core.Data;

namespace DaliMaster.Core.Services;

/// <summary>Backup/ripristino dell'impianto: export/import JSON + persistenza SQLite.</summary>
public sealed class BackupService
{
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    public async Task ExportJsonAsync(BackupProject project, string path, CancellationToken ct = default)
    {
        await using var fs = File.Create(path);
        await JsonSerializer.SerializeAsync(fs, project, JsonOpts, ct);
    }

    public async Task<BackupProject> ImportJsonAsync(string path, CancellationToken ct = default)
    {
        await using var fs = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<BackupProject>(fs, JsonOpts, ct)
               ?? throw new InvalidDataException("JSON non valido");
    }

    public void SaveToDb(BackupProject project)
    {
        using var db = new AppDbContext();
        db.EnsureReady();
        var pe = new ProjectEntity { Name = project.Name, CreatedUtc = project.CreatedUtc };
        foreach (var d in project.Devices)
        {
            var de = new DeviceEntity { ShortAddr = d.ShortAddr, Name = d.Name, DeviceType = d.DeviceType };
            for (int g = 0; g < 16; g++) if (d.Groups[g]) de.Groups.Add(new GroupMembershipEntity { GroupIndex = g });
            for (int s = 0; s < 16; s++) if (d.Scenes[s] >= 0) de.Scenes.Add(new SceneValueEntity { SceneIndex = s, Level = d.Scenes[s] });
            pe.Devices.Add(de);
        }
        db.Projects.Add(pe);
        db.SaveChanges();
    }

    public IReadOnlyList<ProjectEntity> ListProjects()
    {
        using var db = new AppDbContext();
        db.EnsureReady();
        return db.Projects.OrderByDescending(p => p.CreatedUtc).ToList();
    }
}
