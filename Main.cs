// Program.cs
using System;
using System.Diagnostics;
using System.IO;

namespace Aslan;

class Program
{
    // 🦁 FEED DE PAQUETES PERSONALIZADO (definido en código)
    private static readonly string CustomFeed = "http://nexus.uclv.edu.cu/repository/nuget/";
   
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            MostrarAyuda();
            return;
        }

        string command = args[0];
        var nugetArgs = new System.Collections.Generic.List<string>(args);

        // Inyectar -Source si el comando lo requiere y no está presente
        if (EsComandoQueRequiereFeed(command) && !TieneFuente(args))
        {
            nugetArgs.Add("-Source");
            nugetArgs.Add(CustomFeed);
        }

        Console.WriteLine($"🦁 Aslan: ejecutando nuget {string.Join(' ', nugetArgs)}");
        Console.WriteLine($"📦 Usando feed: {CustomFeed}");

        string nugetPath = EncontrarNuGet();

        var startInfo = new ProcessStartInfo
        {
            FileName = nugetPath,
            Arguments = string.Join(' ', nugetArgs),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = false
        };

        using (var process = Process.Start(startInfo))
        {
            process.OutputDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    Console.WriteLine(e.Data);
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    Console.Error.WriteLine($"❌ {e.Data}");
            };

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            process.WaitForExit();
            Environment.ExitCode = process.ExitCode;
        }
    }

    static bool EsComandoQueRequiereFeed(string cmd)
    {
        return cmd.Equals("install", StringComparison.OrdinalIgnoreCase) ||
                cmd.Equals("restore", StringComparison.OrdinalIgnoreCase) ||
                cmd.Equals("update", StringComparison.OrdinalIgnoreCase) ||
                cmd.Equals("list", StringComparison.OrdinalIgnoreCase);
    }

    static bool TieneFuente(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i].Equals("-Source", StringComparison.OrdinalIgnoreCase) ||
                args[i].Equals("-s", StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    static void MostrarAyuda()
    {
        Console.WriteLine(@"
🦁 Aslan – El león de NuGet

Un wrapper poderoso para nuget.exe que usa un feed de paquetes preconfigurado.

🚀 Uso: aslan <comando> [argumentos]

🔧 Comandos comunes:
install <paquete>     Instala un paquete
restore               Restaura paquetes de un proyecto
update                Actualiza paquetes
list                  Lista paquetes disponibles
sources               Muestra las fuentes configuradas
pack                  Crea un paquete .nupkg

📌 Ejemplos:
aslan install Newtonsoft.Json
aslan restore MiProyecto.csproj
aslan list AutoMapper

📦 Todos los comandos usan automáticamente el feed:
" + CustomFeed + @"

💡 Si especificas tu propio -Source, Aslan lo respetará.
");
    }

    static string EncontrarNuGet()
    {
        string[] posiblesRutas = {
            "nuget",
            "nuget.exe",
            @"C:\Program Files (x86)\NuGet\nuget.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "VisualStudio", "NuGet", "nuget.exe"),
            "./tools/nuget.exe"
        };

        foreach (var ruta in posiblesRutas)
        {
            if (string.IsNullOrEmpty(ruta)) continue;
            if (File.Exists(ruta)) return ruta;
        }

        Console.Error.WriteLine("❌ No se encontró nuget.exe. Asegúrate de:");
        Console.Error.WriteLine("   - Tener NuGet en el PATH");
        Console.Error.WriteLine("   - O descargarlo desde https://dist.nuget.org/win-x86-commandline/latest/nuget.exe");
        Environment.Exit(1);
        return null;
    }
}
