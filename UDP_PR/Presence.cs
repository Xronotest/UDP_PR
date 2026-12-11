using System.Net;
using System.Net.Sockets;
using System.Text;

namespace UDP_PR;

public static class Presence
{
    public const int DefaultPort = 9004;

    public static async Task RunClientAsync(
        string host,
        string name,
        int port = DefaultPort)
    {
        using var udp = new UdpClient(0);
        var server = new IPEndPoint(IPAddress.Parse(host), port);
        using var cts = new CancellationTokenSource();

        Task sendLoop = Task.Run(async () =>
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));
            byte[] alive = Encoding.UTF8.GetBytes($"ALIVE|{name}");

            try
            {
                do
                {
                    await udp.SendAsync(alive, server, cts.Token);
                }
                while (await timer.WaitForNextTickAsync(cts.Token));
            }
            catch (OperationCanceledException)
            {
            }
        });

        Console.WriteLine($"Клиент \"{name}\" запущен. Нажмите Enter для выхода.");
        await Task.Run(Console.ReadLine);

        cts.Cancel();
        await sendLoop;

        byte[] bye = Encoding.UTF8.GetBytes($"BYE|{name}");
        await udp.SendAsync(bye, server);
    }
}
