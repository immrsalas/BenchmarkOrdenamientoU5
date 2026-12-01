namespace BenchmarkOrdenamientoU5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbTamano = new ComboBox();
            btnEjecutar = new Button();
            btnEjecutarTodo = new Button();
            lblEstado = new Label();
            progressBar1 = new ProgressBar();
            dgvResultados = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // cmbTamano
            // 
            cmbTamano.FormattingEnabled = true;
            cmbTamano.Items.AddRange(new object[] { "10000", "50000", "100000" });
            cmbTamano.Location = new Point(23, 58);
            cmbTamano.Name = "cmbTamano";
            cmbTamano.Size = new Size(212, 38);
            cmbTamano.TabIndex = 0;
            // 
            // btnEjecutar
            // 
            btnEjecutar.Location = new Point(23, 141);
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Size = new Size(369, 40);
            btnEjecutar.TabIndex = 1;
            btnEjecutar.Text = "Ejecutar Benchmark (3 Escenarios)";
            btnEjecutar.UseVisualStyleBackColor = true;
            btnEjecutar.Click += btnEjecutar_Click;
            // 
            // btnEjecutarTodo
            // 
            btnEjecutarTodo.Location = new Point(429, 141);
            btnEjecutarTodo.Name = "btnEjecutarTodo";
            btnEjecutarTodo.Size = new Size(426, 40);
            btnEjecutarTodo.TabIndex = 2;
            btnEjecutarTodo.Text = "Ejecutar Batería Completa (10k, 50k, 100k)";
            btnEjecutarTodo.UseVisualStyleBackColor = true;
            btnEjecutarTodo.Click += btnEjecutarTodo_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(23, 231);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(259, 30);
            lblEstado.TabIndex = 3;
            lblEstado.Text = "Listo para iniciar pruebas...";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(23, 302);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(309, 40);
            progressBar1.TabIndex = 4;
            // 
            // dgvResultados
            // 
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(23, 372);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.RowHeadersWidth = 72;
            dgvResultados.Size = new Size(1554, 456);
            dgvResultados.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1605, 855);
            Controls.Add(dgvResultados);
            Controls.Add(progressBar1);
            Controls.Add(lblEstado);
            Controls.Add(btnEjecutarTodo);
            Controls.Add(btnEjecutar);
            Controls.Add(cmbTamano);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTamano;
        private Button btnEjecutar;
        private Button btnEjecutarTodo;
        private Label lblEstado;
        private ProgressBar progressBar1;
        private DataGridView dgvResultados;
    }
}
