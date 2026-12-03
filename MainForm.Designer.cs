using static System.Net.Mime.MediaTypeNames;

namespace CycleSortDual;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private GroupBox grpInput = new(), grpOptions = new(), grpResults = new(), grpLog = new();
    private Label lblInput = new(), lblCount = new(), lblCase = new(), lblOrder = new();
    private Label lblOriginal = new(), lblSorted = new(), lblWrites = new(), lblComparisons = new(), lblCycles = new();
    private TextBox txtInput = new(), txtOriginal = new(), txtSorted = new(), txtLog = new();
    private NumericUpDown nudCount = new();
    private ComboBox cmbCases = new();
    private RadioButton rbAsc = new(), rbDesc = new();
    private Button btnRandom = new(), btnLoadCase = new(), btnSort = new(), btnClear = new();

    private void InitializeComponent()
    {
        SuspendLayout();
        Font = new Font("Segoe UI", 9.75F);
        AnchorStyles wide = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // 1. Datos de entrada
        grpInput.Text = "1. Datos de entrada"; grpInput.SetBounds(12, 10, 856, 125); grpInput.Anchor = wide;
        lblInput.Text = "Números enteros separados por comas:"; lblInput.AutoSize = true; lblInput.Location = new Point(15, 25);
        txtInput.SetBounds(15, 47, 826, 27); txtInput.Anchor = wide;
        lblCount.Text = "Cantidad:"; lblCount.AutoSize = true; lblCount.Location = new Point(15, 92);
        nudCount.SetBounds(85, 88, 60, 27); nudCount.Minimum = 1; nudCount.Maximum = 200; nudCount.Value = 10;
        btnRandom.Text = "Generar aleatorios"; btnRandom.SetBounds(160, 86, 150, 31); btnRandom.Click += btnRandom_Click;
        lblCase.Text = "Caso de prueba:"; lblCase.AutoSize = true; lblCase.Location = new Point(335, 92);
        cmbCases.SetBounds(445, 88, 200, 28); cmbCases.DropDownStyle = ComboBoxStyle.DropDownList;
        btnLoadCase.Text = "Cargar caso"; btnLoadCase.SetBounds(660, 86, 110, 31); btnLoadCase.Click += btnLoadCase_Click;
        grpInput.Controls.AddRange(new Control[] { lblInput, txtInput, lblCount, nudCount, btnRandom, lblCase, cmbCases, btnLoadCase });

        // 2. Opciones
        grpOptions.Text = "2. Opciones"; grpOptions.SetBounds(12, 141, 856, 62); grpOptions.Anchor = wide;
        lblOrder.Text = "Orden:"; lblOrder.AutoSize = true; lblOrder.Location = new Point(15, 28);
        rbAsc.Text = "Ascendente"; rbAsc.AutoSize = true; rbAsc.Checked = true; rbAsc.Location = new Point(75, 26);
        rbDesc.Text = "Descendente"; rbDesc.AutoSize = true; rbDesc.Location = new Point(190, 26);
        btnSort.Text = "Ordenar"; btnSort.SetBounds(560, 19, 130, 34); btnSort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSort.Click += btnSort_Click;
        btnClear.Text = "Limpiar"; btnClear.SetBounds(700, 19, 140, 34); btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClear.Click += btnClear_Click;
        grpOptions.Controls.AddRange(new Control[] { lblOrder, rbAsc, rbDesc, btnSort, btnClear });

        // 3. Resultados
        grpResults.Text = "3. Resultados"; grpResults.SetBounds(12, 209, 856, 118); grpResults.Anchor = wide;
        lblOriginal.Text = "Original:"; lblOriginal.AutoSize = true; lblOriginal.Location = new Point(15, 28);
        txtOriginal.SetBounds(90, 25, 751, 27); txtOriginal.ReadOnly = true; txtOriginal.Anchor = wide;
        lblSorted.Text = "Ordenado:"; lblSorted.AutoSize = true; lblSorted.Location = new Point(15, 62);
        txtSorted.SetBounds(90, 59, 751, 27); txtSorted.ReadOnly = true; txtSorted.Anchor = wide;
        lblWrites.Text = "Escrituras: 0"; lblWrites.AutoSize = true; lblWrites.Location = new Point(15, 92);
        lblComparisons.Text = "Comparaciones: 0"; lblComparisons.AutoSize = true; lblComparisons.Location = new Point(200, 92);
        lblCycles.Text = "Ciclos: 0"; lblCycles.AutoSize = true; lblCycles.Location = new Point(420, 92);
        foreach (Label l in new[] { lblWrites, lblComparisons, lblCycles }) l.Font = new Font(Font, FontStyle.Bold);
        grpResults.Controls.AddRange(new Control[] { lblOriginal, txtOriginal, lblSorted, txtSorted, lblWrites, lblComparisons, lblCycles });

        // 4. Registro paso a paso
        grpLog.Text = "4. Registro paso a paso (ciclos y escrituras)"; grpLog.SetBounds(12, 333, 856, 265);
        grpLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtLog.Dock = DockStyle.Fill; txtLog.Multiline = true; txtLog.ReadOnly = true; txtLog.WordWrap = false;
        txtLog.ScrollBars = ScrollBars.Both; txtLog.Font = new Font("Consolas", 9.75F);
        grpLog.Controls.Add(txtLog);

        // Formulario
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(880, 610);
        MinimumSize = new Size(720, 560);
        Text = "Cycle Sort — Ordenamiento por ciclos (.NET 8)";
        StartPosition = FormStartPosition.CenterScreen;
        AcceptButton = btnSort;
        Controls.AddRange(new Control[] { grpInput, grpOptions, grpResults, grpLog });
        ResumeLayout(false);
    }
}