using System.Net;
using System.Net.Sockets;
using Spectre.Console;

namespace microsoft.botsay;

public class PortScanner
{
    public static async Task Run()
    {
        var defaultIp = GetLocalIpAddress();

        var panel = new Panel(new Markup($"[grey]IP Detectada:[/] [bold springgreen1]{defaultIp}[/]"));
        panel.Border = BoxBorder.Rounded;
        panel.Header = new PanelHeader("[bold cyan] CONFIGURACIÓN DE ESCANEO [/]");
        AnsiConsole.Write(panel);

        var targetHost = AnsiConsole.Prompt(
            new TextPrompt<string>("[grey]Introduce la IP objetivo (Enter para default):[/]")
                .AllowEmpty()
                .DefaultValue(defaultIp)
                .PromptStyle("springgreen1"));

        AnsiConsole.WriteLine();
        
        var openPorts = new List<int>();
        int totalPorts = 1024;

        await AnsiConsole.Progress()
            .AutoClear(false)
            .Columns(new ProgressColumn[] 
            {
                new TaskDescriptionColumn(),    // Descripción
                new ProgressBarColumn(),        // La barra [======]
                new PercentageColumn(),         // 50%
                new SpinnerColumn(Spinner.Known.Aesthetic), // Animación extra
            })
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask($"[green]Escaneando {targetHost}...[/]", new ProgressTaskSettings { MaxValue = totalPorts });

                var tasks = new List<Task>();
                using var semaphore = new SemaphoreSlim(50);

                for (int port = 1; port <= totalPorts; port++)
                {
                    await semaphore.WaitAsync();
                    int currentPort = port;
                    
                    tasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            if (await IsPortOpen(targetHost, currentPort))
                            {
                                lock (openPorts) { openPorts.Add(currentPort); }
                                // Pequeño log visual si encuentra algo (opcional)
                                // AnsiConsole.MarkupLine($"[grey]Found:[/][springgreen1] {currentPort}[/]");
                            }
                        }
                        finally
                        {
                            semaphore.Release();
                            task.Increment(1);
                        }
                    }));
                }
                await Task.WhenAll(tasks);
            });

        ShowResults(targetHost, openPorts);
    }

    static async Task<bool> IsPortOpen(string host, int port)
    {
        using (var client = new TcpClient())
        {
            try
            {
                var connectTask = client.ConnectAsync(host, port);
                if (await Task.WhenAny(connectTask, Task.Delay(200)) == connectTask)
                {
                    return client.Connected;
                }
                return false;
            }
            catch { return false; }
        }
    }

    static void ShowResults(string host, List<int> ports)
    {
        var table = new Table();
        table.Border(TableBorder.DoubleEdge);
        table.BorderColor(Color.SpringGreen1);
        table.Title($"[bold white]REPORTE DE ESCANEO: {host}[/]");

        table.AddColumn(new TableColumn("[cyan]Puerto[/]").Centered());
        table.AddColumn(new TableColumn("[cyan]Estado[/]").Centered());
        table.AddColumn(new TableColumn("[cyan]Servicio (Probable)[/]").Centered());

        if (ports.Count == 0)
        {
            table.AddRow("-", "[red]Cerrados/Filtrados[/]", "-");
        }
        else
        {
            foreach (var port in ports.OrderBy(x => x))
            {
                string service = GetServiceName(port);
                table.AddRow(
                    $"[bold springgreen1]{port}[/]", 
                    "[bold springgreen1]ABIERTO[/]", 
                    $"[grey]{service}[/]"
                );
            }
        }

        AnsiConsole.Write(table);
        AnsiConsole.Write(new Rule("[grey]End of Scan[/]"));
    }

    static string GetLocalIpAddress()
    {
        try
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                    return ip.ToString();
            }
        }
        catch {}
        return "127.0.0.1";
    }

    // Un diccionario simple para adivinar servicios comunes
    static string GetServiceName(int port) => port switch
    {
        21 => "FTP",
        22 => "SSH",
        23 => "Telnet",
        25 => "SMTP",
        53 => "DNS",
        80 => "HTTP",
        110 => "POP3",
        135 => "RPC",
        139 => "NetBIOS",
        143 => "IMAP",
        443 => "HTTPS",
        445 => "SMB",
        3306 => "MySQL",
        3389 => "RDP",
        _ => "Desconocido"
    };
}