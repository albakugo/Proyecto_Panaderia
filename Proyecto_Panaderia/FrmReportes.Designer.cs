namespace Proyecto_Panaderia
{
    partial class FrmReportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.btnGenerarVentas = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.chartComparativo = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvComparativo = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.clbProductos = new System.Windows.Forms.CheckedListBox();
            this.btnComparar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpMes2 = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpMes1 = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartComparativo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComparativo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(880, 809);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvVentas);
            this.tabPage1.Controls.Add(this.btnGenerarVentas);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.dtpFin);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.dtpInicio);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(872, 780);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Ventas por Producto";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvVentas
            // 
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentas.Location = new System.Drawing.Point(33, 165);
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.RowHeadersWidth = 51;
            this.dgvVentas.RowTemplate.Height = 24;
            this.dgvVentas.Size = new System.Drawing.Size(795, 500);
            this.dgvVentas.TabIndex = 6;
            // 
            // btnGenerarVentas
            // 
            this.btnGenerarVentas.Font = new System.Drawing.Font("Consolas", 12F);
            this.btnGenerarVentas.Location = new System.Drawing.Point(701, 93);
            this.btnGenerarVentas.Name = "btnGenerarVentas";
            this.btnGenerarVentas.Size = new System.Drawing.Size(127, 39);
            this.btnGenerarVentas.TabIndex = 5;
            this.btnGenerarVentas.Text = "Generar";
            this.btnGenerarVentas.UseVisualStyleBackColor = true;
            this.btnGenerarVentas.Click += new System.EventHandler(this.btnGenerarVentas_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Consolas", 12F);
            this.label3.Location = new System.Drawing.Point(372, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(153, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Fecha de fin:";
            // 
            // dtpFin
            // 
            this.dtpFin.Font = new System.Drawing.Font("Consolas", 12F);
            this.dtpFin.Location = new System.Drawing.Point(320, 101);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(253, 31);
            this.dtpFin.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Consolas", 12F);
            this.label2.Location = new System.Drawing.Point(69, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(186, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Fecha de inicio:";
            // 
            // dtpInicio
            // 
            this.dtpInicio.Font = new System.Drawing.Font("Consolas", 12F);
            this.dtpInicio.Location = new System.Drawing.Point(33, 101);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.Size = new System.Drawing.Size(253, 31);
            this.dtpInicio.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Consolas", 16.2F);
            this.label1.Location = new System.Drawing.Point(303, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(300, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ventas por producto";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.chartComparativo);
            this.tabPage2.Controls.Add(this.dgvComparativo);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.clbProductos);
            this.tabPage2.Controls.Add(this.btnComparar);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.dtpMes2);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.dtpMes1);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(872, 780);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Comparativo Mensual";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // chartComparativo
            // 
            chartArea1.Name = "ChartArea1";
            this.chartComparativo.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartComparativo.Legends.Add(legend1);
            this.chartComparativo.Location = new System.Drawing.Point(35, 510);
            this.chartComparativo.Name = "chartComparativo";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartComparativo.Series.Add(series1);
            this.chartComparativo.Size = new System.Drawing.Size(795, 251);
            this.chartComparativo.TabIndex = 17;
            this.chartComparativo.Text = "chart1";
            // 
            // dgvComparativo
            // 
            this.dgvComparativo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComparativo.Location = new System.Drawing.Point(35, 240);
            this.dgvComparativo.Name = "dgvComparativo";
            this.dgvComparativo.RowHeadersWidth = 51;
            this.dgvComparativo.RowTemplate.Height = 24;
            this.dgvComparativo.Size = new System.Drawing.Size(795, 250);
            this.dgvComparativo.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Consolas", 12F);
            this.label7.Location = new System.Drawing.Point(662, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 23);
            this.label7.TabIndex = 15;
            this.label7.Text = "Productos:";
            // 
            // clbProductos
            // 
            this.clbProductos.Font = new System.Drawing.Font("Consolas", 12F);
            this.clbProductos.FormattingEnabled = true;
            this.clbProductos.Location = new System.Drawing.Point(605, 62);
            this.clbProductos.Name = "clbProductos";
            this.clbProductos.Size = new System.Drawing.Size(225, 108);
            this.clbProductos.TabIndex = 14;
            // 
            // btnComparar
            // 
            this.btnComparar.Font = new System.Drawing.Font("Consolas", 12F);
            this.btnComparar.Location = new System.Drawing.Point(381, 173);
            this.btnComparar.Name = "btnComparar";
            this.btnComparar.Size = new System.Drawing.Size(127, 39);
            this.btnComparar.TabIndex = 12;
            this.btnComparar.Text = "Comparar";
            this.btnComparar.UseVisualStyleBackColor = true;
            this.btnComparar.Click += new System.EventHandler(this.btnComparar_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Consolas", 12F);
            this.label4.Location = new System.Drawing.Point(407, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 23);
            this.label4.TabIndex = 11;
            this.label4.Text = "Mes 2:";
            // 
            // dtpMes2
            // 
            this.dtpMes2.Font = new System.Drawing.Font("Consolas", 12F);
            this.dtpMes2.Location = new System.Drawing.Point(322, 96);
            this.dtpMes2.Name = "dtpMes2";
            this.dtpMes2.Size = new System.Drawing.Size(253, 31);
            this.dtpMes2.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Consolas", 12F);
            this.label5.Location = new System.Drawing.Point(128, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 23);
            this.label5.TabIndex = 9;
            this.label5.Text = "Mes 1:";
            // 
            // dtpMes1
            // 
            this.dtpMes1.Font = new System.Drawing.Font("Consolas", 12F);
            this.dtpMes1.Location = new System.Drawing.Point(35, 96);
            this.dtpMes1.Name = "dtpMes1";
            this.dtpMes1.Size = new System.Drawing.Size(253, 31);
            this.dtpMes1.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Consolas", 16.2F);
            this.label6.Location = new System.Drawing.Point(243, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(180, 33);
            this.label6.TabIndex = 7;
            this.label6.Text = "Comparativo";
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Proyecto_Panaderia.Properties.Resources.reportes;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(904, 833);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmReportes";
            this.Text = "Reportes de Ventas";
            this.Load += new System.EventHandler(this.FrmReportes_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartComparativo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComparativo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpInicio;
        private System.Windows.Forms.DataGridView dgvVentas; // Ahora en TabPage1
        private System.Windows.Forms.Button btnGenerarVentas;

        // Controles de Comparativo
        private System.Windows.Forms.DataGridView dgvComparativo; // Ahora en TabPage2
        private System.Windows.Forms.DataVisualization.Charting.Chart chartComparativo; // Ahora en TabPage2
        private System.Windows.Forms.Button btnComparar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpMes2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpMes1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckedListBox clbProductos;
    }
}