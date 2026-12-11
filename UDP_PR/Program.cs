using System.Text;
using UDP_PR;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string mode = args.Length > 0 ? args[0].ToLowerInvariant() : "";

switch (mode)
{
    case "basics":
        {
            string host = args.Length > 1 ? args[1] : "26.34.125.244";
            int port = args.Length > 2 && int.TryParse(args[2], out int p) ? p : 9001;
            await Basics.RunClientAsync(host, port);
            break;
        }

    case "flood":
        {
            string host = args.Length > 1 ? args[1] : "26.34.125.244";
            int port = args.Length > 2 && int.TryParse(args[2], out int p) ? p : 9002;
            await Flood.RunClientAsync(host, port, count: 10_000, packetSize: 256);
            break;
        }

    case "discover-client":
        {
            string broadcast = args.Length > 1 ? args[1] : "255.255.255.255";
            await Discovery.RunClientAsync(broadcast);
            break;
        }

    case "presence-client":
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Использование: presence-client <host> <имя>");
                break;
            }

            await Presence.RunClientAsync(args[1], args[2], Presence.DefaultPort);
            break;
        }

    default:
        Console.WriteLine("Использование:");
        Console.WriteLine("  basics [host] [port]");
        Console.WriteLine("  flood [host] [port]");
        Console.WriteLine("  discover-client [broadcast]");
        Console.WriteLine("  presence-client <host> <имя>");
        break;
}
