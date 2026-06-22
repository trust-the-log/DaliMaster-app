using Microsoft.EntityFrameworkCore;

namespace DaliMaster.Core.Data;

public class AppDbContext : DbContext
{
    public DbSet<ProjectEntity> Projects => Set<ProjectEntity>();
    public DbSet<DeviceEntity> Devices => Set<DeviceEntity>();
    public DbSet<GroupMembershipEntity> GroupMemberships => Set<GroupMembershipEntity>();
    public DbSet<SceneValueEntity> SceneValues => Set<SceneValueEntity>();
    public DbSet<EventLogEntity> EventLogs => Set<EventLogEntity>();

    private readonly string _dbPath;
    public AppDbContext(string? dbPath = null)
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DaliMaster");
        Directory.CreateDirectory(dir);
        _dbPath = dbPath ?? Path.Combine(dir, "dalimaster.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={_dbPath}");

    public void EnsureReady() => Database.EnsureCreated();
}
