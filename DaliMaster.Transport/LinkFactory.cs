using System.IO.Ports;
using System.Management;
using System.Text.RegularExpressions;
using DaliMaster.Core.Abstractions;

namespace DaliMaster.Transport;

public sealed class LinkFactory : ILinkFactory
{
    private const string OurVid = "303A";   // Espressif
    private const string OurPid = "4002";   // DaliMaster
    private const string OurName = "DaliMaster Gateway";

    public IDaliLink Create(ConnectionSettings s) => s.Kind switch
    {
        LinkKind.Serial => new SerialLink(s.PortName, s.BaudRate),
        LinkKind.Tcp    => new TcpLink(s.Host, s.Port),
        _ => throw new ArgumentOutOfRangeException(),
    };

    public IReadOnlyList<string> ListSerialPorts() => SerialPort.GetPortNames().OrderBy(NumOf).ToList();

    public IReadOnlyList<SerialPortInfo> ListSerialPortsDetailed()
    {
        var desc = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (OperatingSystem.IsWindows())
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    @"root\CIMV2", "SELECT Name, PNPDeviceID FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'");
                foreach (ManagementObject mo in searcher.Get())
                {
                    string name = mo["Name"]?.ToString() ?? "";
                    var m = Regex.Match(name, @"\((COM\d+)\)");
                    if (!m.Success) continue;
                    string port = m.Groups[1].Value;
                    string friendly = name[..m.Index].Trim();
                    string pnp = mo["PNPDeviceID"]?.ToString() ?? "";

                    var vp = Regex.Match(pnp, @"VID_([0-9A-Fa-f]{4})&PID_([0-9A-Fa-f]{4})");
                    if (vp.Success &&
                        vp.Groups[1].Value.Equals(OurVid, StringComparison.OrdinalIgnoreCase) &&
                        vp.Groups[2].Value.Equals(OurPid, StringComparison.OrdinalIgnoreCase))
                    {
                        desc[port] = OurName;
                        continue;
                    }

                    string bus = TryBusReportedDesc(mo);
                    desc[port] = !string.IsNullOrWhiteSpace(bus) && !bus.Equals("USB Serial Device", StringComparison.OrdinalIgnoreCase)
                        ? bus
                        : friendly;   
                }
            }
            catch { /* WMI */ }
        }

        var list = new List<SerialPortInfo>();
        foreach (var p in SerialPort.GetPortNames())
            list.Add(new SerialPortInfo(p, desc.TryGetValue(p, out var d) ? d : ""));
        return list.OrderBy(x => NumOf(x.Port)).ToList();
    }

    private static string TryBusReportedDesc(ManagementObject entity)
    {
        try
        {
            var inP = entity.GetMethodParameters("GetDeviceProperties");
            inP["devicePropertyKeys"] = new[] { "DEVPKEY_Device_BusReportedDeviceDesc" };
            using var outP = entity.InvokeMethod("GetDeviceProperties", inP, null);
            if (outP?["deviceProperties"] is ManagementBaseObject[] props && props.Length > 0)
                return props[0]["Data"]?.ToString() ?? "";
        }
        catch { }
        return "";
    }

    private static int NumOf(string com)
        => int.TryParse(new string(com.Where(char.IsDigit).ToArray()), out var n) ? n : int.MaxValue;
}
