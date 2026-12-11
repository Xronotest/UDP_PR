using System.Net;
using System.Net.Sockets;
using System.Text;

namespace UDP_PR;

public static class Discovery
{
    public const int DiscoveryPort = 5001;

    public static async Task RunClientAsync(
        string broadcastAddress = "255.255.255.255",
        int timeoutMs = 2000)
    {
        using var udp = new UdpClient(0) { EnableBroadcast = true };
        var broadcast = new IPEndPoint(IPAddress.Parse(broadcastAddress), DiscoveryPort);

        await udp.SendAsync(Encoding.UTF8.GetBytes("DISCOVER"), broadcast);

        using var cts = new CancellationTokenSource(timeoutMs);
        var found = new HashSet<(string Name, IPAddress Ip, int TcpPort)>();

        while (true)
        {
            UdpReceiveResult reply;
            try
            {
                reply = await udp.ReceiveAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            string text = Encoding.UTF8.GetString(reply.Buffer).Trim();
            string[] parts = text.Split('|');
            if (parts.Length != 3 ||
                !string.Equals(parts[0], "HERE", StringComparison.Ordinal) ||
                !int.TryParse(parts[2], out int tcpPort) ||
                tcpPort is < 1 or > 65535)
            {
                continue;
            }

            string serverName = parts[1];
            IPAddress serverIp = reply.RemoteEndPoint.Address.IsIPv4MappedToIPv6
                ? reply.RemoteEndPoint.Address.MapToIPv4()
                : reply.RemoteEndPoint.Address;

            if (found.Add((serverName, serverIp, tcpPort)))
                Console.WriteLine($"{serverName} — {serverIp}, TCP-порт {tcpPort}");
        }

        if (found.Count == 0)
            Console.WriteLine("Серверы не найдены.");
    }
}
