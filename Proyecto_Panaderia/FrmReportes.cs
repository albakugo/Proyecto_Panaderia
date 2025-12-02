using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Proyecto_Panaderia.Backend.Services;

namespace Proyecto_Panaderia
{
    public partial class FrmReportes : Form
    {
        private ReporteService svc = new ReporteService();

        public FrmReportes()
        {
            InitializeComponent();
            this.Load += FrmReportes_Load;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            dtpInicio.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpFin.Value = DateTime.Now;

            dtpMes1.Value = DateTime.Now.AddMonths(-1);
            dtpMes2.Value = DateTime.Now;

            CargarListaProductos();
        }

        // REPORTE DETALLADO 
        private void btnGenerarVentas_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpInicio.Value > dtpFin.Value)
                {
                    MessageBox.Show("Fechas incorrectas.");
                    return;
                }

                var dt = svc.ReporteVentasDetallado(dtpInicio.Value, dtpFin.Value);

                dgvVentas.DataSource = null;
                dgvVentas.Columns.Clear();
                dgvVentas.AutoGenerateColumns = true;
                dgvVentas.DataSource = dt;

                if (dgvVentas.Columns["ID"] != null)
                    dgvVentas.Columns["ID"].DisplayIndex = 0; // ID primero

                // Formatos
                if (dgvVentas.Columns["Precio"] != null)
                    dgvVentas.Columns["Precio"].DefaultCellStyle.Format = "C2";
                if (dgvVentas.Columns["Total"] != null)
                    dgvVentas.Columns["Total"].DefaultCellStyle.Format = "C2";

                dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dt.Rows.Count == 0)
                    MessageBox.Show("No se encontraron ventas en este periodo.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarListaProductos()
        {
            try
            {
                DataTable dtProductos = svc.ObtenerListaProductosSimple();
                ((ListBox)clbProductos).DataSource = dtProductos;
                ((ListBox)clbProductos).DisplayMember = "nombre";
                ((ListBox)clbProductos).ValueMember = "id";
            }
            catch { }
        }

        // COMPARATIVO
        private void btnComparar_Click(object sender, EventArgs e)
        {
            List<int> idsSeleccionados = new List<int>();

            // Que selecciono el usuario
            foreach (var item in clbProductos.CheckedItems)
            {
                DataRowView row = item as DataRowView;
                if (row != null) idsSeleccionados.Add(Convert.ToInt32(row["id"]));
            }

            DateTime f1 = dtpMes1.Value;
            DateTime f2 = dtpMes2.Value;

            try
            {
                DataTable dt = svc.ReporteComparativo(f1.Month, f1.Year, f2.Month, f2.Year, idsSeleccionados);

                dgvComparativo.DataSource = null;
                dgvComparativo.Columns.Clear();
                dgvComparativo.AutoGenerateColumns = true;
                dgvComparativo.DataSource = dt;
                dgvComparativo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // MOSTRAR ID AL PRINCIPIO 
                if (dgvComparativo.Columns["ID"] != null)
                {
                    dgvComparativo.Columns["ID"].Visible = true;
                    dgvComparativo.Columns["ID"].DisplayIndex = 0;
                    dgvComparativo.Columns["ID"].Width = 50;
                }

                string nombreMes1 = f1.ToString("MMMM yyyy").ToUpper();
                string nombreMes2 = f2.ToString("MMMM yyyy").ToUpper();

                if (dgvComparativo.Columns["Ventas_Mes_1"] != null)
                    dgvComparativo.Columns["Ventas_Mes_1"].HeaderText = "Ventas " + nombreMes1;

                if (dgvComparativo.Columns["Ventas_Mes_2"] != null)
                    dgvComparativo.Columns["Ventas_Mes_2"].HeaderText = "Ventas " + nombreMes2;

                // Formatos
                if (dgvComparativo.Columns["Precio"] != null)
                    dgvComparativo.Columns["Precio"].DefaultCellStyle.Format = "C2";

                GenerarGrafica(dt, nombreMes1, nombreMes2);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void GenerarGrafica(DataTable dt, string tituloSerie1, string tituloSerie2)
        {
            chartComparativo.Series.Clear();
            chartComparativo.Titles.Clear();
            chartComparativo.Titles.Add("Unidades Vendidas");

            Series s1 = chartComparativo.Series.Add(tituloSerie1);
            Series s2 = chartComparativo.Series.Add(tituloSerie2);

            s1.ChartType = SeriesChartType.Column;
            s2.ChartType = SeriesChartType.Column;

            if (chartComparativo.ChartAreas.Count == 0)
                chartComparativo.ChartAreas.Add(new ChartArea("Default"));
            if (chartComparativo.Legends.Count == 0)
                chartComparativo.Legends.Add(new Legend("Leyenda"));

            foreach (DataRow row in dt.Rows)
            {
                string prod = row["Producto"].ToString();
                int v1 = (int)Convert.ToDecimal(row["Ventas_Mes_1"]);
                int v2 = (int)Convert.ToDecimal(row["Ventas_Mes_2"]);

                if (v1 > 0 || v2 > 0)
                {
                    s1.Points.AddXY(prod, v1);
                    s2.Points.AddXY(prod, v2);
                }
            }
        }
    }
}