namespace Parqueadero.Escritorio
{
    partial class FormIngresos
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            panelRegistro = new Panel();
            lblAvisoVehiculos = new Label();
            chkSoloActivos = new CheckBox();
            btnEliminar = new Button();
            btnRegistrarSalida = new Button();
            btnRegistrarEntrada = new Button();
            txtTarifaHora = new TextBox();
            lblTarifa = new Label();
            cmbVehiculo = new ComboBox();
            lblVehiculo = new Label();
            panelTabla = new Panel();
            lblUltimoPago = new Label();
            lblResumen = new Label();
            dgvIngresos = new DataGridView();
            errorProvider = new ErrorProvider(components);
            panelEncabezado.SuspendLayout();
            panelRegistro.SuspendLayout();
            panelTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(15, 118, 110);
            panelEncabezado.Controls.Add(lblSubtitulo);
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(940, 74);
            panelEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(22, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(280, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Control de Ingresos y Salidas";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.FromArgb(204, 251, 241);
            lblSubtitulo.Location = new Point(24, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(510, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Selecciona un vehículo registrado en el ComboBox, registra la entrada y calcula el pago al salir";
            // 
            // panelRegistro
            // 
            panelRegistro.BackColor = Color.White;
            panelRegistro.Controls.Add(lblAvisoVehiculos);
            panelRegistro.Controls.Add(chkSoloActivos);
            panelRegistro.Controls.Add(btnEliminar);
            panelRegistro.Controls.Add(btnRegistrarSalida);
            panelRegistro.Controls.Add(btnRegistrarEntrada);
            panelRegistro.Controls.Add(txtTarifaHora);
            panelRegistro.Controls.Add(lblTarifa);
            panelRegistro.Controls.Add(cmbVehiculo);
            panelRegistro.Controls.Add(lblVehiculo);
            panelRegistro.Dock = DockStyle.Top;
            panelRegistro.Location = new Point(0, 74);
            panelRegistro.Name = "panelRegistro";
            panelRegistro.Size = new Size(940, 134);
            panelRegistro.TabIndex = 1;
            // 
            // lblVehiculo
            // 
            lblVehiculo.AutoSize = true;
            lblVehiculo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblVehiculo.ForeColor = Color.FromArgb(51, 65, 85);
            lblVehiculo.Location = new Point(22, 14);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Size = new Size(140, 17);
            lblVehiculo.TabIndex = 0;
            lblVehiculo.Text = "Vehículo (ComboBox):";
            // 
            // cmbVehiculo
            // 
            cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cmbVehiculo.FormattingEnabled = true;
            cmbVehiculo.Location = new Point(22, 36);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(340, 25);
            cmbVehiculo.TabIndex = 1;
            cmbVehiculo.SelectedIndexChanged += cmbVehiculo_SelectedIndexChanged;
            // 
            // lblTarifa
            // 
            lblTarifa.AutoSize = true;
            lblTarifa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTarifa.ForeColor = Color.FromArgb(51, 65, 85);
            lblTarifa.Location = new Point(384, 14);
            lblTarifa.Name = "lblTarifa";
            lblTarifa.Size = new Size(118, 17);
            lblTarifa.TabIndex = 2;
            lblTarifa.Text = "Tarifa por hora ($):";
            // 
            // txtTarifaHora
            // 
            txtTarifaHora.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtTarifaHora.Location = new Point(384, 36);
            txtTarifaHora.MaxLength = 8;
            txtTarifaHora.Name = "txtTarifaHora";
            txtTarifaHora.Size = new Size(135, 25);
            txtTarifaHora.TabIndex = 3;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = Color.FromArgb(15, 118, 110);
            btnRegistrarEntrada.Cursor = Cursors.Hand;
            btnRegistrarEntrada.FlatAppearance.BorderSize = 0;
            btnRegistrarEntrada.FlatStyle = FlatStyle.Flat;
            btnRegistrarEntrada.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRegistrarEntrada.ForeColor = Color.White;
            btnRegistrarEntrada.Location = new Point(542, 30);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(155, 36);
            btnRegistrarEntrada.TabIndex = 4;
            btnRegistrarEntrada.Text = "Registrar entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // btnRegistrarSalida
            // 
            btnRegistrarSalida.BackColor = Color.FromArgb(37, 99, 235);
            btnRegistrarSalida.Cursor = Cursors.Hand;
            btnRegistrarSalida.FlatAppearance.BorderSize = 0;
            btnRegistrarSalida.FlatStyle = FlatStyle.Flat;
            btnRegistrarSalida.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRegistrarSalida.ForeColor = Color.White;
            btnRegistrarSalida.Location = new Point(707, 30);
            btnRegistrarSalida.Name = "btnRegistrarSalida";
            btnRegistrarSalida.Size = new Size(210, 36);
            btnRegistrarSalida.TabIndex = 5;
            btnRegistrarSalida.Text = "Marcar salida y cobrar";
            btnRegistrarSalida.UseVisualStyleBackColor = false;
            btnRegistrarSalida.Click += btnRegistrarSalida_Click;
            // 
            // lblAvisoVehiculos
            // 
            lblAvisoVehiculos.AutoSize = true;
            lblAvisoVehiculos.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblAvisoVehiculos.ForeColor = Color.FromArgb(100, 116, 139);
            lblAvisoVehiculos.Location = new Point(22, 74);
            lblAvisoVehiculos.Name = "lblAvisoVehiculos";
            lblAvisoVehiculos.Size = new Size(260, 15);
            lblAvisoVehiculos.TabIndex = 6;
            lblAvisoVehiculos.Text = "Tarifa sugerida automática según Carro o Moto.";
            // 
            // chkSoloActivos
            // 
            chkSoloActivos.AutoSize = true;
            chkSoloActivos.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            chkSoloActivos.ForeColor = Color.FromArgb(51, 65, 85);
            chkSoloActivos.Location = new Point(22, 98);
            chkSoloActivos.Name = "chkSoloActivos";
            chkSoloActivos.Size = new Size(290, 21);
            chkSoloActivos.TabIndex = 7;
            chkSoloActivos.Text = "Mostrar solo vehículos actualmente adentro";
            chkSoloActivos.UseVisualStyleBackColor = true;
            chkSoloActivos.CheckedChanged += chkSoloActivos_CheckedChanged;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(767, 86);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(150, 32);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar ingreso";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // panelTabla
            // 
            panelTabla.BackColor = Color.FromArgb(241, 245, 249);
            panelTabla.Controls.Add(lblUltimoPago);
            panelTabla.Controls.Add(lblResumen);
            panelTabla.Controls.Add(dgvIngresos);
            panelTabla.Dock = DockStyle.Fill;
            panelTabla.Location = new Point(0, 208);
            panelTabla.Name = "panelTabla";
            panelTabla.Size = new Size(940, 352);
            panelTabla.TabIndex = 2;
            // 
            // dgvIngresos
            // 
            dgvIngresos.AllowUserToAddRows = false;
            dgvIngresos.AllowUserToDeleteRows = false;
            dgvIngresos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIngresos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngresos.BackgroundColor = Color.White;
            dgvIngresos.BorderStyle = BorderStyle.None;
            dgvIngresos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIngresos.Location = new Point(22, 16);
            dgvIngresos.MultiSelect = false;
            dgvIngresos.Name = "dgvIngresos";
            dgvIngresos.ReadOnly = true;
            dgvIngresos.RowHeadersVisible = false;
            dgvIngresos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngresos.Size = new Size(896, 292);
            dgvIngresos.TabIndex = 0;
            // 
            // lblResumen
            // 
            lblResumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumen.ForeColor = Color.FromArgb(51, 65, 85);
            lblResumen.Location = new Point(22, 320);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(210, 15);
            lblResumen.TabIndex = 1;
            lblResumen.Text = "Mostrando 0 registros · Activos: 0";
            // 
            // lblUltimoPago
            // 
            lblUltimoPago.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblUltimoPago.AutoSize = true;
            lblUltimoPago.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUltimoPago.ForeColor = Color.FromArgb(15, 118, 110);
            lblUltimoPago.Location = new Point(560, 320);
            lblUltimoPago.Name = "lblUltimoPago";
            lblUltimoPago.Size = new Size(180, 15);
            lblUltimoPago.TabIndex = 2;
            lblUltimoPago.Text = "Último cobro: sin liquidaciones";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FormIngresos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 560);
            Controls.Add(panelTabla);
            Controls.Add(panelRegistro);
            Controls.Add(panelEncabezado);
            MinimumSize = new Size(860, 520);
            Name = "FormIngresos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Control de Ingresos y Salidas";
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            panelRegistro.ResumeLayout(false);
            panelRegistro.PerformLayout();
            panelTabla.ResumeLayout(false);
            panelTabla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelEncabezado = null!;
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Panel panelRegistro = null!;
        private Label lblVehiculo = null!;
        private ComboBox cmbVehiculo = null!;
        private Label lblTarifa = null!;
        private TextBox txtTarifaHora = null!;
        private Button btnRegistrarEntrada = null!;
        private Button btnRegistrarSalida = null!;
        private Label lblAvisoVehiculos = null!;
        private CheckBox chkSoloActivos = null!;
        private Button btnEliminar = null!;
        private Panel panelTabla = null!;
        private DataGridView dgvIngresos = null!;
        private Label lblResumen = null!;
        private Label lblUltimoPago = null!;
        private ErrorProvider errorProvider = null!;
    }
}
