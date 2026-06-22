namespace DaliMaster.Core.Data;

public class ProjectEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "Progetto";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public List<DeviceEntity> Devices { get; set; } = new();
}

public class DeviceEntity
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int ShortAddr { get; set; }
    public string Name { get; set; } = "";
    public int DeviceType { get; set; } = -1;
    public string? Notes { get; set; }
    public List<GroupMembershipEntity> Groups { get; set; } = new();
    public List<SceneValueEntity> Scenes { get; set; } = new();
}

public class GroupMembershipEntity
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int GroupIndex { get; set; }
}

public class SceneValueEntity
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int SceneIndex { get; set; }
    public int Level { get; set; }
}

public class EventLogEntity
{
    public int Id { get; set; }
    public DateTime Utc { get; set; } = DateTime.UtcNow;
    public string Level { get; set; } = "info";
    public string Source { get; set; } = "";
    public string Message { get; set; } = "";
}
