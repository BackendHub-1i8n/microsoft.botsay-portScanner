using System.Text;
using Spectre.Console;

namespace microsoft.botsay;

internal class Program
{
    static async Task Main(string[] args)
    {
        ShowHeader();

        if (args.Length == 0)
        {
            ShowHelp();
            return;
        }

        string command = args[0].ToLower();

        if (command == "scan")
        {
            ShowBotUltimate("Initiating Port Scanner...");
            await PortScanner.Run();
        }
        else
        {
            string message = string.Join(' ', args).Replace("[", "[[").Replace("]", "]]");
            ShowBotUltimate(message);
        }
    }

    // --- AQUÍ ABAJO VA EL CÓDIGO DEL BOT QUE YA TENÍAS ---
    // (Lo mantengo igual para no perder funcionalidad)

    static void ShowBotUltimate(string msg)
    {
        // Animación breve
        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("springgreen1"))
            .Start("Procesando...", ctx => { Thread.Sleep(600); });

        string rawBot = @"
                      \
                       \
                          ....
                          ....'
                           ....
                        ..........
                    .............'..'..
                 ................'..'.....
               .......'..........'..'..'....
              ........'..........'..'..'.....
             .'....'..'..........'..'.......'.
             .'..................'...   ......
             .  ......'.........         .....
             .    _            __        ......
            ..    #            ##        ......
           ....       .                 .......
           ......  .......          ............
            ................  ......................
            ........................'................
           ......................'..'......    .......
        .........................'..'.....       .......
     ........    ..'.............'..'....      ..........
   ..'..'...      ...............'.......      ..........
  ...'......     ...... ..........  ......         .......
 ...........   .......              ........        ......
.......        '...'.'.              '.'.'.'         ....
.......       .....'..               ..'.....
   ..       ..........               ..'........
          ............               ..............
         .............               '..............
        ...........'..              .'.'............
       ...............              .'.'.............
      .............'..               ..'..'...........
      ...............                 .'..............
       .........                        ..............
        .....
";
        var messagePanel = new Panel(new Markup($"[bold white]{msg}[/]"));
        messagePanel.Border = BoxBorder.Rounded;
        messagePanel.BorderColor(Color.SpringGreen1);
        messagePanel.Header = new PanelHeader("[black on springgreen1] SYSTEM MESSAGE [/]");
        messagePanel.Padding = new Padding(2, 1, 2, 1);
        AnsiConsole.Write(messagePanel);
        
        string gradientBot = ApplyGradient(rawBot, new Color(159, 239, 0), new Color(0, 100, 255));
        AnsiConsole.Write(new Markup(gradientBot));
    }

    static void ShowHeader()
    {
        var font = new FigletText("CYBERNETIC - PORT - SCANNER")
            .Color(Color.SpringGreen1);
        AnsiConsole.Write(font.Centered().Color(Color.SpringGreen1));
        AnsiConsole.Write(new Rule("[green]Microsoft Cybernetic Interface[/]"));
        AnsiConsole.WriteLine();
    }

    static void ShowHelp()
    {
        var table = new Table();
        table.Border(TableBorder.Rounded);
        table.BorderColor(Color.Grey30);
        table.AddColumn(new TableColumn("[green]Comando[/]").Centered());
        table.AddColumn(new TableColumn("[green]Descripción[/]"));

        table.AddRow("dotnet run -- <msg>", "El bot dice un mensaje.");
        table.AddRow("dotnet run -- scan", "Inicia el escáner de puertos.");
        
        AnsiConsole.Write(table);
    }

    static string ApplyGradient(string text, Color start, Color end)
    {
        var sb = new StringBuilder();
        var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        int steps = lines.Length;

        for (int i = 0; i < steps; i++)
        {
            float t = (float)i / (steps - 1);
            if (steps <= 1) t = 0;
            byte r = (byte)(start.R + (end.R - start.R) * t);
            byte g = (byte)(start.G + (end.G - start.G) * t);
            byte b = (byte)(start.B + (end.B - start.B) * t);
            sb.AppendLine($"[rgb({r},{g},{b})]{lines[i]}[/]");
        }
        return sb.ToString();
    }
}