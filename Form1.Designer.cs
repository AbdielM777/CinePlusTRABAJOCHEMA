namespace CinePlus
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
            cbFunciones = new ComboBox();
            lblAsiento = new Label();
            txtAsiento = new TextBox();
            btnComprar = new Button();
            dgvBoletos = new DataGridView();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBoletos).BeginInit();
            SuspendLayout();
            // 
            // cbFunciones
            // 
            cbFunciones.FormattingEnabled = true;
            cbFunciones.Location = new Point(636, 78);
            cbFunciones.Name = "cbFunciones";
            cbFunciones.Size = new Size(121, 23);
            cbFunciones.TabIndex = 0;
            cbFunciones.SelectedIndexChanged += cbFunciones_SelectedIndexChanged_1;
            // 
            // lblAsiento
            // 
            lblAsiento.AutoSize = true;
            lblAsiento.Location = new Point(636, 31);
            lblAsiento.Name = "lblAsiento";
            lblAsiento.Size = new Size(47, 15);
            lblAsiento.TabIndex = 1;
            lblAsiento.Text = "Asiento";
            // 
            // txtAsiento
            // 
            txtAsiento.Location = new Point(636, 49);
            txtAsiento.Name = "txtAsiento";
            txtAsiento.Size = new Size(100, 23);
            txtAsiento.TabIndex = 2;
            txtAsiento.TextChanged += txtAsiento_TextChanged;
            // 
            // btnComprar
            // 
            btnComprar.Location = new Point(636, 107);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(121, 73);
            btnComprar.TabIndex = 3;
            btnComprar.Text = "Comprar";
            btnComprar.UseVisualStyleBackColor = true;
            btnComprar.Click += btnComprar_Click_1;
            // 
            // dgvBoletos
            // 
            dgvBoletos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBoletos.Location = new Point(32, 30);
            dgvBoletos.Name = "dgvBoletos";
            dgvBoletos.Size = new Size(598, 150);
            dgvBoletos.TabIndex = 4;
            dgvBoletos.CellContentClick += dgvBoletos_CellContentClick;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(694, 31);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 5;
            lblEstado.Text = "Estado";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(768, 208);
            Controls.Add(lblEstado);
            Controls.Add(dgvBoletos);
            Controls.Add(btnComprar);
            Controls.Add(txtAsiento);
            Controls.Add(lblAsiento);
            Controls.Add(cbFunciones);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvBoletos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbFunciones;
        private Label lblAsiento;
        private TextBox txtAsiento;
        private Button btnComprar;
        private DataGridView dgvBoletos;
        private Label lblEstado;
    }
}
