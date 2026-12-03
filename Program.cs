using System.Runtime.InteropServices;

namespace CycleSortDual;

/// <summary>
/// Punto de entrada único. Sin argumentos abre la ventana (Windows Forms);
/// con --consola (o -c) trabaja en la consola. En ambos casos usa CycleSortAlgorithm.
/// </summary>
internal static class Program
{
    [DllImport("kernel32.dll")]
    private static extern bool FreeConsole();

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Any(ConsoleRunner.IsModeFlag))
            return ConsoleRunner.Run(args);          // MODO CONSOLA

        FreeConsole();                               // MODO VENTANA: se oculta la consola vacía
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.Run(new MainForm());
        return 0;
    }
}