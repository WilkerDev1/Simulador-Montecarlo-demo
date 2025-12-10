using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MonteCarloSim
{
    public partial class Form1 : Form
    {
        // Instancias de los Servicios (Los otros integrantes)
        private MonteCarloEngine _engine = new MonteCarloEngine();
        private ChartService _chartService = new ChartService();
        private ReportService _reportService = new ReportService();

        // Controles UI
        private TextBox txtPrecio, txtPlazo, txtVolatilidad, txtDeriva, txtSimulaciones, txtTasaLibre, txtInflacion;
        private ComboBox cmbUnidadTiempo, cmbUnidadVol, cmbUnidadDeriva;
        private NumericUpDown numHilos;
        private RichTextBox rtbResultados;
        private Button btnSimular;

        // Gráficos
        private TabControl tabGraficos;
        private Chart chartLineas, chartHistograma, chartPastel, chartCaja;

        public Form1()
        {
            InitializeComponent();
            ConstruirInterfaz(); // Método UI (Largo pero necesario)
        }

        private void BtnSimular_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. RECOLECTAR DATOS (Persona A)
                var param = LeerParametrosUI();

                // 2. PREPARAR UI
                rtbResultados.Text = "Procesando...";
                rtbResultados.Refresh();

                // 3. EJECUTAR MOTOR (Persona B)
                var resultados = _engine.EjecutarSimulacion(param);

                // 4. GENERAR REPORTES (Persona D)
                _reportService.GenerarReporte(rtbResultados, resultados, param);

                // 5. DIBUJAR GRÁFICOS (Persona C)
                _chartService.DibujarTrayectorias(chartLineas, resultados, param);
                _chartService.DibujarHistograma(chartHistograma, resultados.PreciosFinales);
                _chartService.DibujarPastel(chartPastel, resultados.PreciosFinales, param.CapitalInicial);
                _chartService.DibujarBoxPlot(chartCaja, resultados.PreciosFinales);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // --- MÉTODOS AUXILIARES DE UI (Persona A) ---

        private SimulationParameters LeerParametrosUI()
        {
            // Validaciones básicas
            if (!double.TryParse(txtPrecio.Text, out double precio)) throw new Exception("Precio inválido");
            if (!int.TryParse(txtPlazo.Text, out int plazo)) throw new Exception("Plazo inválido");
            // ... (resto de validaciones aquí, simplificadas para brevedad)

            // Conversión de Tiempo
            int dias = 0;
            string tiempo = cmbUnidadTiempo.SelectedItem.ToString();
            if (tiempo == "Días") dias = plazo;
            else if (tiempo == "Meses") dias = plazo * 21;
            else dias = plazo * 252;

            // Lectura cruda
            double volRaw = double.Parse(txtVolatilidad.Text);
            double derRaw = double.Parse(txtDeriva.Text);
            double tasaLibre = double.Parse(txtTasaLibre.Text);
            double inflacion = double.Parse(txtInflacion.Text);

            // Normalización
            double volDiaria = (cmbUnidadVol.SelectedItem.ToString() == "Anual") ? (volRaw / 100.0) / Math.Sqrt(252) : volRaw / 100.0;
            double derDiaria = (cmbUnidadDeriva.SelectedItem.ToString() == "Anual") ? (derRaw / 100.0) / 252.0 : derRaw / 100.0;
            double tasaLibreDiaria = (tasaLibre / 100.0) / 252.0;
            double tasaInflacionDiaria = Math.Pow(1 + (inflacion / 100.0), 1.0 / 252.0) - 1;

            return new SimulationParameters
            {
                CapitalInicial = precio,
                DiasTotales = dias,
                VolatilidadDiaria = volDiaria,
                DerivaDiaria = derDiaria,
                NumeroSimulaciones = int.Parse(txtSimulaciones.Text),
                TasaLibreDiaria = tasaLibreDiaria,
                TasaInflacionDiaria = tasaInflacionDiaria,
                InflacionInputTotal = inflacion,
                Hilos = (int)numHilos.Value
            };
        }

        private void ConstruirInterfaz()
        {
            this.Size = new Size(1350, 900);
            this.Text = "Dashboard Modular - Monte Carlo Paralelo";
            this.BackColor = Color.WhiteSmoke;

            Panel panelControles = new Panel { Parent = this, Dock = DockStyle.Left, Width = 340, BackColor = Color.White, AutoScroll = true, Padding = new Padding(15) };
            int yPos = 10;

            void AddLbl(string t, Color c) { new Label { Parent = panelControles, Text = t, Top = yPos, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = c }; yPos += 20; }

            // --- Construcción de Controles (Igual que antes, solo copiamos la estructura visual) ---
            AddLbl("1. DATOS DEL ACTIVO", Color.DarkSlateGray);
            txtPrecio = new TextBox { Parent = panelControles, Text = "10000", Top = yPos, Left = 120, Width = 180 }; yPos += 30;

            txtPlazo = new TextBox { Parent = panelControles, Text = "1", Top = yPos, Left = 60, Width = 50 };
            cmbUnidadTiempo = new ComboBox { Parent = panelControles, Top = yPos, Left = 120, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbUnidadTiempo.Items.AddRange(new object[] { "Días", "Meses", "Años" }); cmbUnidadTiempo.SelectedIndex = 2; yPos += 35;

            txtVolatilidad = new TextBox { Parent = panelControles, Text = "20", Top = yPos, Left = 120, Width = 80 };
            cmbUnidadVol = new ComboBox { Parent = panelControles, Top = yPos, Left = 210, Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbUnidadVol.Items.AddRange(new object[] { "Diaria", "Anual" }); cmbUnidadVol.SelectedIndex = 1; yPos += 30;

            txtDeriva = new TextBox { Parent = panelControles, Text = "12", Top = yPos, Left = 120, Width = 80 };
            cmbUnidadDeriva = new ComboBox { Parent = panelControles, Top = yPos, Left = 210, Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbUnidadDeriva.Items.AddRange(new object[] { "Diaria", "Anual" }); cmbUnidadDeriva.SelectedIndex = 1; yPos += 40;

            AddLbl("2. CONTEXTO ECONÓMICO", Color.DarkBlue);
            txtTasaLibre = new TextBox { Parent = panelControles, Text = "5", Top = yPos, Left = 120, Width = 180 }; yPos += 30;
            txtInflacion = new TextBox { Parent = panelControles, Text = "4", Top = yPos, Left = 120, Width = 180 }; yPos += 40;

            AddLbl("3. MOTOR PARALELO", Color.DarkRed);
            txtSimulaciones = new TextBox { Parent = panelControles, Text = "5000", Top = yPos, Left = 120, Width = 180 }; yPos += 30;
            numHilos = new NumericUpDown { Parent = panelControles, Top = yPos, Left = 120, Width = 180, Minimum = 1, Maximum = 64, Value = Environment.ProcessorCount }; yPos += 45;

            btnSimular = new Button { Parent = panelControles, Text = "CALCULAR RIESGO", Top = yPos, Width = 290, Height = 50, BackColor = Color.RoyalBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSimular.Click += BtnSimular_Click; yPos += 60;

            rtbResultados = new RichTextBox { Parent = panelControles, Top = yPos, Left = 10, Width = 290, Height = 250, BorderStyle = BorderStyle.None, BackColor = Color.WhiteSmoke, ReadOnly = true, Text = "Esperando..." };

            // Pestañas
            tabGraficos = new TabControl { Parent = this, Dock = DockStyle.Fill };
            chartLineas = CrearChart("Trayectorias");
            AddTab(chartLineas, "Trayectorias");

            chartHistograma = CrearChart("Distribución");
            AddTab(chartHistograma, "Histograma");

            chartPastel = CrearChart("Probabilidad");
            AddTab(chartPastel, "Pastel");

            chartCaja = CrearChart("Rango");
            AddTab(chartCaja, "Box Plot");

            panelControles.BringToFront();
        }

        private void AddTab(Chart c, string title) { TabPage t = new TabPage(title); c.Parent = t; tabGraficos.TabPages.Add(t); }

        private Chart CrearChart(string title)
        {
            Chart c = new Chart { Dock = DockStyle.Fill };
            ChartArea a = new ChartArea("Main");
            a.AxisX.MajorGrid.LineColor = Color.LightGray; a.AxisY.MajorGrid.LineColor = Color.LightGray;
            c.ChartAreas.Add(a);
            c.Titles.Add(new Title(title, Docking.Top, new Font("Segoe UI", 12, FontStyle.Bold), Color.Black));
            c.Legends.Add(new Legend { Docking = Docking.Bottom });
            return c;
        }
    }
}