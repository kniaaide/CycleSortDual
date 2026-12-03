namespace CycleSortDual;

/// <summary>Casos de prueba compartidos por la ventana (ComboBox) y por la consola (menú 3).</summary>
public static class TestData
{
    public static readonly IReadOnlyList<(string Name, int[] Values)> Cases = new List<(string Name, int[] Values)>
    {
        ("Desordenado (5 datos)", new[] { 5, 3, 1, 4, 2 }),
        ("Con repetidos",         new[] { 4, 2, 4, 1, 2 }),
        ("Prueba descendente",    new[] { 7, 2, 9, 4, 6 }),
        ("Casi ordenado",         new[] { 1, 2, 4, 3, 5 }),
        ("Ya ordenado",           new[] { 1, 2, 3, 4, 5 }),
        ("Inverso",               new[] { 5, 4, 3, 2, 1 }),
        ("Mixto (8 datos)",       new[] { 1, 8, 3, 9, 10, 10, 2, 4 })
    };
}
