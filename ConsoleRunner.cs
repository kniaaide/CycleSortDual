using System.Globalization;
using System.Text;

namespace CycleSortDual;

/// <summary>Modo consola: menú interactivo o ejecución directa por argumentos. Usa CycleSortAlgorithm.</summary>
public static class ConsoleRunner
{
    private const int MaxItems = 1000;

    public static bool IsModeFlag(string a) =>
        a.Equals("--consola", StringComparison.OrdinalIgnoreCase) || a.Equals("-c", StringComparison.OrdinalIgnoreCase) ||
        a.Equals("/c", StringComparison.OrdinalIgnoreCase);

    public static int Run(string[] args)
    {
        try { Console.OutputEncoding = Encoding.UTF8; } catch { /* consola sin soporte: se ignora */ }

        List<string> rest = args.Where(a => !IsModeFlag(a)).ToList();
        if (rest.Any(a => a is "--ayuda" or "-h" or "/?")) { PrintHelp(); return 0; }

        bool ascending = !rest.Any(a => a is "--desc" or "-d");
        rest.RemoveAll(a => a is "--desc" or "-d" or "--asc" or "-a");

        if (rest.Count > 0) return RunOnce(string.Join(" ", rest), ascending);   // ej.: --consola 5,3,1,4,2 --desc
        RunInteractive();
        return 0;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("Cycle Sort (C# .NET 8) - ventana y consola");
        Console.WriteLine();
        Console.WriteLine("  CycleSortDual.exe                              Abre la ventana (Windows Forms)");
        Console.WriteLine("  CycleSortDual.exe --consola                    Modo consola interactivo");
        Console.WriteLine("  CycleSortDual.exe --consola 5,3,1,4,2          Ordena directo (ascendente)");
        Console.WriteLine("  CycleSortDual.exe --consola 5,3,1,4,2 --desc   Ordena en orden descendente");
        Console.WriteLine("  CycleSortDual.exe --ayuda --consola            Muestra esta ayuda");
    }

    private static int RunOnce(string text, bool ascending)
    {
        if (!TryParse(text, out int[] data, out string error))
        {
            Console.Error.WriteLine("Error: " + error);
            return 1;
        }
        Show(data, ascending);
        return 0;
    }

    private static void RunInteractive()
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("   CYCLE SORT - modo consola");
        Console.WriteLine("==============================================");
        try
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("  1) Escribir mis propios números");
                Console.WriteLine("  2) Generar números aleatorios");
                Console.WriteLine("  3) Usar un caso de prueba");
                Console.WriteLine("  0) Salir");
                string option = Ask("Elige una opción: ").Trim();

                int[] data;
                switch (option)
                {
                    case "0": return;
                    case "1": data = AskNumbers(); break;
                    case "2": data = AskRandom(); break;
                    case "3": data = AskTestCase(); break;
                    default: Console.WriteLine("Opción no válida."); continue;
                }
                if (data == null) continue;              // el usuario canceló o se equivocó: vuelve al menú

                Show(data, AskOrder());
            }
        }
        catch (EndOfStreamException) { /* se cerró la entrada (Ctrl+Z): termina sin error */ }
    }

    private static int[] AskNumbers()
    {
        while (true)
        {
            string line = Ask("Números separados por comas o espacios (Enter vacío = volver): ");
            if (line.Trim().Length == 0) return null;
            if (TryParse(line, out int[] data, out string error)) return data;
            Console.WriteLine("Error: " + error);
        }
    }

    private static int[] AskRandom()
    {
        string line = Ask("¿Cuántos números? (1 a 200, Enter = 10): ").Trim();
        int count = 10;
        if (line.Length > 0 && (!int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out count) || count < 1 || count > 200))
        {
            Console.WriteLine("Error: escribe un entero entre 1 y 200.");
            return null;
        }
        return Enumerable.Range(0, count).Select(_ => Random.Shared.Next(1, 100)).ToArray();
    }

    private static int[] AskTestCase()
    {
        for (int i = 0; i < TestData.Cases.Count; i++)
            Console.WriteLine($"  {i + 1}) {TestData.Cases[i].Name,-24} [{string.Join(", ", TestData.Cases[i].Values)}]");

        string line = Ask("Número de caso: ").Trim();
        if (int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) && n >= 1 && n <= TestData.Cases.Count)
            return TestData.Cases[n - 1].Values;

        Console.WriteLine("Error: caso no válido.");
        return null;
    }

    private static bool AskOrder()
    {
        string line = Ask("Orden: [A]scendente o [D]escendente (Enter = ascendente): ").Trim();
        return !line.StartsWith("d", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Ejecuta Cycle Sort y muestra el paso a paso, el resultado y las métricas.</summary>
    private static void Show(int[] data, bool ascending)
    {
        CycleSortResult r = CycleSortAlgorithm.Sort(data, ascending);

        Console.WriteLine();
        Console.WriteLine("--- Paso a paso ---");
        foreach (string line in r.Log) Console.WriteLine(line);

        Console.WriteLine();
        Console.WriteLine("--- Resultado ---");
        Console.WriteLine($"Arreglo original: [{string.Join(", ", data)}]");
        Console.WriteLine($"Arreglo ordenado: [{string.Join(", ", r.Sorted)}]");
        Console.WriteLine($"Escrituras: {r.Writes} | Comparaciones: {r.Comparisons} | Ciclos: {r.Cycles}");
    }

    private static string Ask(string prompt)
    {
        Console.Write(prompt);
        string line = Console.ReadLine();
        if (line == null) throw new EndOfStreamException();
        return line;
    }

    /// <summary>Convierte "5, 3 1;4" en un arreglo de enteros; devuelve un mensaje si hay un dato inválido.</summary>
    public static bool TryParse(string text, out int[] data, out string error)
    {
        data = Array.Empty<int>();
        error = "";
        string[] tokens = text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (tokens.Length == 0) { error = "escribe al menos un número entero."; return false; }
        if (tokens.Length > MaxItems) { error = $"el máximo es de {MaxItems} elementos."; return false; }

        var list = new List<int>(tokens.Length);
        foreach (string token in tokens)
        {
            if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                error = $"\"{token}\" no es un número entero válido.";
                return false;
            }
            list.Add(value);
        }
        data = list.ToArray();
        return true;
    }
}