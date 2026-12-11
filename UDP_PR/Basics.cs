using System.Net;
using System.Net.Sockets;
using System.Text;

namespace UDP_PR;

public static class Basics
{
    public static async Task RunClientAsync(string host = "127.0.0.1", int port = 9001)
    {
        using var udp = new UdpClient(0);
        var server = new IPEndPoint(IPAddress.Parse(host), port);

        byte[] payload = Encoding.UTF8.GetBytes("ping");
        await udp.SendAsync(payload, server);

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        try
        {
            UdpReceiveResult reply = await udp.ReceiveAsync(cts.Token);
            Console.WriteLine($"[{reply.RemoteEndPoint}] {Encoding.UTF8.GetString(reply.Buffer)}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Таймаут: датаграмма могла потеряться.");
        }
    }
}
