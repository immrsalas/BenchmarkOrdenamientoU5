using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BenchmarkOrdenamientoU5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarTabla();
            if (cmbTamano.Items.Count > 0) cmbTamano.SelectedIndex = 0;
        }

        private void ConfigurarTabla()
        {
            dgvResultados.Columns.Clear();
            dgvResultados.Columns.Add("Tamano", "Registros (N)");
            dgvResultados.Columns.Add("Escenario", "Condición Inicial");
            dgvResultados.Columns.Add("Burbuja", "Burbuja (ms)");
            dgvResultados.Columns.Add("QuickSort", "Quicksort (ms)");
            dgvResultados.Columns.Add("ShellSort", "ShellSort (ms)");
            dgvResultados.Columns.Add("Radix", "Radix Sort (ms)");
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.ReadOnly = true;
        }

        private async void btnEjecutar_Click(object sender, EventArgs e)
        {
            if (cmbTamano.SelectedItem == null) return;
            int n = int.Parse(cmbTamano.SelectedItem.ToString());

            dgvResultados.Rows.Clear();
            await EjecutarPruebasPorTamano(n);
        }

        private async void btnEjecutarTodo_Click(object sender, EventArgs e)
        {
            dgvResultados.Rows.Clear();
            int[] tamanos = { 10000, 50000, 100000 };

            foreach (int n in tamanos)
            {
                await EjecutarPruebasPorTamano(n);
            }
            lblEstado.Text = "¡Batería completa finalizada con éxito!";
        }

        private async Task EjecutarPruebasPorTamano(int n)
        {
            btnEjecutar.Enabled = false;
            btnEjecutarTodo.Enabled = false;
            progressBar1.Value = 0;

            string[] escenarios = { "Aleatorio", "Ordenado", "Inverso" };
            int paso = 100 / escenarios.Length;

            foreach (string escenario in escenarios)
            {
                lblEstado.Text = $"Evaluando {n:N0} registros - Escenario: {escenario}...";

                // Generamos el arreglo base una sola vez por escenario
                int[] datosBase = SortingAlgorithms.GenerarDatos(n, escenario);

                // Clonamos el arreglo para cada algoritmo para que compitan en igualdad de condiciones
                double tBurbuja = await MedirTiempoAsync((int[])datosBase.Clone(), SortingAlgorithms.Burbuja);
                double tQuick = await MedirTiempoAsync((int[])datosBase.Clone(), SortingAlgorithms.QuickSort);
                double tShell = await MedirTiempoAsync((int[])datosBase.Clone(), SortingAlgorithms.ShellSort);
                double tRadix = await MedirTiempoAsync((int[])datosBase.Clone(), SortingAlgorithms.RadixSort);

                dgvResultados.Rows.Add(
                    n.ToString("N0"),
                    escenario,
                    tBurbuja.ToString("F3"),
                    tQuick.ToString("F3"),
                    tShell.ToString("F3"),
                    tRadix.ToString("F3")
                );

                progressBar1.Value = Math.Min(100, progressBar1.Value + paso);
            }

            progressBar1.Value = 100;
            lblEstado.Text = $"Pruebas completadas para {n:N0} registros.";
            btnEjecutar.Enabled = true;
            btnEjecutarTodo.Enabled = true;
        }

        private Task<double> MedirTiempoAsync(int[] arreglo, Action<int[]> metodoOrdenamiento)
        {
            return Task.Run(() =>
            {
                // Forzar recolección de basura antes de medir para evitar picos artificiales
                GC.Collect();
                GC.WaitForPendingFinalizers();

                Stopwatch sw = Stopwatch.StartNew();
                metodoOrdenamiento(arreglo);
                sw.Stop();

                return sw.Elapsed.TotalMilliseconds;
            });
        }
    }
}