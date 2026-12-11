using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;

namespace UDP_PR;

public static class Flood
{
    public static async Task RunClientAsync(
        string host = "127.0.0.1",
        int port = 9002,
        int count = 10_000,
        int packetSize = 256)
    {
        if (packetSize < 4)
            throw new ArgumentOutOfRangeException(nameof(packetSize));

        using var udp = new UdpClient(0);
        var server = new IPEndPoint(IPAddress.Parse(host), port);
        byte[] buffer = new byte[packetSize];

        for (int seq = 0; seq < count; seq++)
        {
            BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(0, 4), seq);
            await udp.SendAsync(buffer, server);
        }

        Console.WriteLine($"Отправлено {count} датаграмм по {packetSize} Б.");
    }
}
