using System.Globalization;

namespace CycleSortDual;

/// <summary>Lógica de la interfaz: lee datos, invoca a CycleSortAlgorithm y muestra resultados.</summary>
public partial class MainForm : Form
{
    private const int MaxItems = 1000;

    public MainForm()
    {
        InitializeComponent();
        cmbCases.Items.AddRange(TestData.Cases.Select(c => (object)c.Name).ToArray());
        cmbCases.SelectedIndex = 0;
    }

    private void btnRandom_Click(object sender, EventArgs e)
    {
        int count = (int)nudCount.Value;
        var values = Enumerable.Range(0, count).Select(_ => Random.Shared.Next(1, 100));
        txtInput.Text = string.Join(", ", values);
    }

    private void btnLoadCase_Click(object sender, EventArgs e)
    {
        if (cmbCases.SelectedIndex >= 0)
            txtInput.Text = string.Join(", ", TestData.Cases[cmbCases.SelectedIndex].Values);
    }

    private void btnSort_Click(object sender, EventArgs e)
    {
        if (!TryParseInput(out int[] data)) return;

        try
        {
            CycleSortResult r = CycleSortAlgorithm.Sort(data, rbAsc.Checked);
            txtOriginal.Text = string.Join(", ", data);
            txtSorted.Text = string.Join(", ", r.Sorted);
            lblWrites.Text = $"Escrituras: {r.Writes}";
            lblComparisons.Text = $"Comparaciones: {r.Comparisons}";
            lblCycles.Text = $"Ciclos: {r.Cycles}";
            txtLog.Text = string.Join(Environment.NewLine, r.Log);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ocurrió un error al ordenar:\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtInput.Clear();
        txtOriginal.Clear();
        txtSorted.Clear();
        txtLog.Clear();
        lblWrites.Text = "Escrituras: 0";
        lblComparisons.Text = "Comparaciones: 0";
        lblCycles.Text = "Ciclos: 0";
        txtInput.Focus();
    }

    /// <summary>Convierte el texto "3, 1, 2" en un arreglo; avisa al usuario si hay datos inválidos.</summary>
    private bool TryParseInput(out int[] data)
    {
        data = Array.Empty<int>();
        string[] tokens = txtInput.Text.Split(new[] { ',', ';' },
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (tokens.Length == 0)
            return Warn("Escribe al menos un número entero o usa «Generar aleatorios».");
        if (tokens.Length > MaxItems)
            return Warn($"El máximo permitido es de {MaxItems} elementos.");

        var list = new List<int>(tokens.Length);
        foreach (string token in tokens)
        {
            if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                return Warn($"«{token}» no es un número entero válido.");
            list.Add(value);
        }

        data = list.ToArray();
        return true;
    }

    private bool Warn(string message)
    {
        MessageBox.Show(message, "Entrada no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        txtInput.Focus();
        return false;
    }
}