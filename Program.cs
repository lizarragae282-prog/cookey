using System;
using System.Collections.Generic;
using System.Linq;
using cake_factory_IECL.Src.application;
using cake_factory_IECL.Src.core.entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class Program
{
    public static void Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();

        PrintHeader();

        // Resolve the service from the host's service provider
        var postreService = host.Services.GetRequiredService<IPostreService>();

        RunApp(postreService);
    }

    private static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((_, services) =>
            {
                services.AddSingleton<IPostreService, PostreService>();
            });

    private static void RunApp(IPostreService postreService)
    {
        // Use Case 1: ListarFrutas
        PrintWithColor("--- Todas las Frutas ---\n", ConsoleColor.Cyan);
        PrintFrutas(postreService.ListarFrutas());

        // Use Case 2: FiltrarFrutasNoruega
        PrintWithColor("\n--- Frutas de Noruega ---\n", ConsoleColor.Cyan);
        PrintFrutas(postreService.FiltrarNoruega());

        // Use Case 3: FiltrarPostresMango
        PrintWithColor("\n--- Postres con Mango ---\n", ConsoleColor.Cyan);
        PrintPostres(postreService.FiltrarMango());

        // Use Case 4: FiltrarPostresEcuador
        PrintWithColor("\n--- Postres de Ecuador ---\n", ConsoleColor.Cyan);
        PrintPostres(postreService.FiltrarEcuador());
    }
    
    private static void PrintHeader()
    {
        Console.WriteLine();
        PrintWithColor(" ╔══════════════════════════════════════════════════════════════════════════════╗\n", ConsoleColor.DarkGray);
        PrintWithColor(" ║           ", ConsoleColor.DarkGray);
        PrintWithColor("CAKE FACTORY MANAGEMENT SYSTEM - IECL", ConsoleColor.Cyan);
        PrintWithColor("                                ║\n", ConsoleColor.DarkGray);
        PrintWithColor(" ╚══════════════════════════════════════════════════════════════════════════════╝\n\n", ConsoleColor.DarkGray);
    }

    private static void PrintPostres(IEnumerable<Postre> postres)
    {
        if (postres == null || !postres.Any())
        {
            Console.WriteLine("No se encontraron postres para este criterio.\n");
            return;
        }

        foreach (var postre in postres)
        {
            PrintWithColor("╔══════════════════════════════════════════════════════════════════════════════╗\n", ConsoleColor.DarkGray);
            Console.Write("║ ");
            PrintWithColor(postre.Nombre.ToUpper(), ConsoleColor.Green); // Changed to Green
            Console.WriteLine();
            PrintWithColor("╠══════════════════════════════════════════════════════════════════════════════╣\n", ConsoleColor.DarkGray);
            Console.WriteLine($"║ Descripción: {postre.Descripcion}");
            
            // Mini-table for Calories and Price
            Console.WriteLine("║");
            Console.WriteLine("║   ╔═══════════════════╦═══════════════════╗");
            Console.Write("║   ║ ");
            PrintWithColor("Calorías".PadRight(17), ConsoleColor.Cyan);
            Console.Write(" ║ ");
            PrintWithColor("Precio".PadRight(17), ConsoleColor.Cyan);
            Console.WriteLine(" ║");
            Console.WriteLine("║   ╠═══════════════════╬═══════════════════╣");
            Console.Write("║   ║ ");
            Console.Write(postre.Calorias.ToString().PadRight(17));
            Console.Write(" ║ ");
            PrintWithColor($"${postre.Precio:F2}".PadRight(17), ConsoleColor.Green);
            Console.WriteLine(" ║");
            Console.WriteLine("║   ╚═══════════════════╩═══════════════════╝");
            Console.WriteLine("║");

            Console.Write("║ País:        ");
            PrintWithColor($"{postre.PaisOrigen}\n", ConsoleColor.Yellow);

            if (postre.Frutas != null && postre.Frutas.Any())
            {
                Console.WriteLine("║ Frutas:");
                foreach (var fruta in postre.Frutas)
                {
                    Console.WriteLine($"║   - {fruta.Nombre} ({fruta.Color})");
                }
            }
            PrintWithColor("╚══════════════════════════════════════════════════════════════════════════════╝\n\n", ConsoleColor.DarkGray);
        }
    }

    private static void PrintFrutas(IEnumerable<Fruta> frutas)
    {
        if (frutas == null || !frutas.Any())
        {
            Console.WriteLine("No se encontraron frutas para este criterio.\n");
            return;
        }

        foreach (var fruta in frutas)
        {
            PrintWithColor("╔══════════════════════════════════════════════════════════════════════════════╗\n", ConsoleColor.DarkGray);
            Console.Write("║ ");
            PrintWithColor(fruta.Nombre.ToUpper(), ConsoleColor.Green); // Changed to Green
            Console.WriteLine();
            PrintWithColor("╠══════════════════════════════════════════════════════════════════════════════╣\n", ConsoleColor.DarkGray);
            Console.WriteLine($"║ Tipo:        {fruta.Tipo}");
            Console.Write("║ País Origen: ");
            PrintWithColor($"{fruta.PaisOrigen}\n", ConsoleColor.Yellow);
            Console.WriteLine($"║ Sabor:       {fruta.Sabor}");
            Console.WriteLine($"║ Color:       {fruta.Color}");
            PrintWithColor("╚══════════════════════════════════════════════════════════════════════════════╝\n\n", ConsoleColor.DarkGray);
        }
    }

    private static void PrintWithColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }
}
