namespace CycleSortDual;

/// <summary>Resultado de una ejecución de Cycle Sort: arreglo ordenado, métricas y bitácora.</summary>
public sealed class CycleSortResult
{
    public int[] Sorted { get; init; } = Array.Empty<int>();
    public int Writes { get; init; }
    public int Comparisons { get; init; }
    public int Cycles { get; init; }
    public List<string> Log { get; init; } = new();
}

/// <summary>
/// Cycle Sort: ordenamiento in situ, no estable, que minimiza las escrituras en memoria.
/// Complejidad temporal: O(n^2) en mejor, promedio y peor caso (por contar menores en cada posición).
/// Complejidad espacial: O(1) auxiliar. Escrituras: a lo más n (cada valor se escribe 0 o 1 veces en su destino).
/// </summary>
public static class CycleSortAlgorithm
{
    public static CycleSortResult Sort(int[] input, bool ascending = true)
    {
        ArgumentNullException.ThrowIfNull(input);

        int[] arr = (int[])input.Clone();          // se trabaja sobre una copia: la entrada no se modifica
        int n = arr.Length, writes = 0, comparisons = 0, cycles = 0;
        var log = new List<string>
        {
            $"Orden {(ascending ? "ascendente" : "descendente")} | n = {n} | arreglo: [{string.Join(", ", arr)}]"
        };

        // ¿'a' debe quedar estrictamente antes que 'b' según el orden elegido?
        bool Before(int a, int b) => ascending ? a < b : a > b;

        // Posición final de 'item': start + cantidad de elementos a su derecha que deben ir antes que él.
        int FindPosition(int item, int start)
        {
            int pos = start;
            for (int i = start + 1; i < n; i++)
            {
                comparisons++;
                if (Before(arr[i], item)) pos++;
            }
            return pos;
        }

        // Escribe 'item' en arr[pos] (UNA escritura) y devuelve el valor desplazado, que será el siguiente a ubicar.
        int Place(int item, int pos)
        {
            int old = arr[pos];
            arr[pos] = item;
            writes++;
            log.Add($"  Escritura {writes}: {item} → posición {pos} (sale {old})");
            return old;
        }

        for (int start = 0; start <= n - 2; start++)
        {
            int item = arr[start];
            int pos = FindPosition(item, start);

            if (pos == start)                       // ya está en su lugar: cero escrituras
            {
                log.Add($"Posición {start}: el valor {item} ya está en su lugar (sin escrituras).");
                continue;
            }

            while (item == arr[pos]) pos++;         // duplicados: se salta a la siguiente posición libre

            cycles++;
            log.Add($"CICLO {cycles} (inicio en posición {start}), valor en mano: {item}");
            item = Place(item, pos);

            while (pos != start)                    // se rota el ciclo hasta volver al punto de inicio
            {
                pos = FindPosition(item, start);
                while (item == arr[pos]) pos++;
                item = Place(item, pos);
            }

            log.Add($"  Ciclo {cycles} cerrado. Arreglo: [{string.Join(", ", arr)}]");
        }

        log.Add($"Total: {writes} escrituras, {comparisons} comparaciones, {cycles} ciclos.");

        return new CycleSortResult
        {
            Sorted = arr,
            Writes = writes,
            Comparisons = comparisons,
            Cycles = cycles,
            Log = log
        };
    }
}