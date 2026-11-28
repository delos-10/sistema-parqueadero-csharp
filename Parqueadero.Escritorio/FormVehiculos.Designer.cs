namespace Parqueadero.Escritorio
{
    partial class FormVehiculos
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
            panelFormulario = new Panel();
            lblSeleccion = new Label();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            txtPropietario = new TextBox();
            lblPropietario = new Label();
            cmbTipo = new ComboBox();
            lblTipo = new Label();
            txtPlaca = new TextBox();
            lblPlaca = new Label();
            panelListado = new Panel();
            lblTotal = new Label();
            dgvVehiculos = new DataGridView();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            errorProvider = new ErrorProvider(components);
            panelEncabezado.SuspendLayout();
            panelFormulario.SuspendLayout();
            panelListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(37, 99, 235);
            panelEncabezado.Controls.Add(lblSubtitulo);
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(880, 74);
            panelEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(22, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(218, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de Vehículos";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.FromArgb(219, 234, 254);
            lblSubtitulo.Location = new Point(24, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(415, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registrar, buscar en vivo, editar y eliminar vehículos con ErrorProvider";
            // 
            // panelFormulario
            // 
            panelFormulario.BackColor = Color.White;
            panelFormulario.Controls.Add(lblSeleccion);
            panelFormulario.Controls.Add(btnLimpiar);
            panelFormulario.Controls.Add(btnEliminar);
            panelFormulario.Controls.Add(btnActualizar);
            panelFormulario.Controls.Add(btnGuardar);
            panelFormulario.Controls.Add(txtPropietario);
            panelFormulario.Controls.Add(lblPropietario);
            panelFormulario.Controls.Add(cmbTipo);
            panelFormulario.Controls.Add(lblTipo);
            panelFormulario.Controls.Add(txtPlaca);
            panelFormulario.Controls.Add(lblPlaca);
            panelFormulario.Dock = DockStyle.Left;
            panelFormulario.Location = new Point(0, 74);
            panelFormulario.Name = "panelFormulario";
            panelFormulario.Size = new Size(300, 466);
            panelFormulario.TabIndex = 1;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSeleccion.ForeColor = Color.FromArgb(37, 99, 235);
            lblSeleccion.Location = new Point(20, 18);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(146, 17);
            lblSeleccion.TabIndex = 0;
            lblSeleccion.Text = "Modo: Nuevo registro";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPlaca.ForeColor = Color.FromArgb(51, 65, 85);
            lblPlaca.Location = new Point(20, 54);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(105, 17);
            lblPlaca.TabIndex = 1;
            lblPlaca.Text = "Placa (ej. ABC123):";
            // 
            // txtPlaca
            // 
            txtPlaca.CharacterCasing = CharacterCasing.Upper;
            txtPlaca.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtPlaca.Location = new Point(20, 76);
            txtPlaca.MaxLength = 10;
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(245, 26);
            txtPlaca.TabIndex = 2;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTipo.ForeColor = Color.FromArgb(51, 65, 85);
            lblTipo.Location = new Point(20, 118);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(109, 17);
            lblTipo.TabIndex = 3;
            lblTipo.Text = "Tipo de vehículo:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Carro", "Moto" });
            cmbTipo.Location = new Point(20, 140);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(245, 27);
            cmbTipo.TabIndex = 4;
            // 
            // lblPropietario
            // 
            lblPropietario.AutoSize = true;
            lblPropietario.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPropietario.ForeColor = Color.FromArgb(51, 65, 85);
            lblPropietario.Location = new Point(20, 184);
            lblPropietario.Name = "lblPropietario";
            lblPropietario.Size = new Size(76, 17);
            lblPropietario.TabIndex = 5;
            lblPropietario.Text = "Propietario:";
            // 
            // txtPropietario
            // 
            txtPropietario.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtPropietario.Location = new Point(20, 206);
            txtPropietario.MaxLength = 100;
            txtPropietario.Name = "txtPropietario";
            txtPropietario.Size = new Size(245, 26);
            txtPropietario.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(20, 258);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(245, 38);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Registrar vehículo";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(15, 118, 110);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Enabled = false;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(20, 306);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(245, 38);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Modificar seleccionado";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Enabled = false;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(20, 354);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(245, 38);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar seleccionado";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(226, 232, 240);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(51, 65, 85);
            btnLimpiar.Location = new Point(20, 404);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(245, 36);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Nuevo / Limpiar campos";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // panelListado
            // 
            panelListado.BackColor = Color.FromArgb(241, 245, 249);
            panelListado.Controls.Add(lblTotal);
            panelListado.Controls.Add(dgvVehiculos);
            panelListado.Controls.Add(txtBuscar);
            panelListado.Controls.Add(lblBuscar);
            panelListado.Dock = DockStyle.Fill;
            panelListado.Location = new Point(300, 74);
            panelListado.Name = "panelListado";
            panelListado.Size = new Size(580, 466);
            panelListado.TabIndex = 2;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBuscar.ForeColor = Color.FromArgb(51, 65, 85);
            lblBuscar.Location = new Point(18, 18);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(240, 17);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar en vivo (placa, tipo o propietario):";
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtBuscar.Location = new Point(18, 40);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Escribe para filtrar en tiempo real...";
            txtBuscar.Size = new Size(544, 25);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.BackgroundColor = Color.White;
            dgvVehiculos.BorderStyle = BorderStyle.None;
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.Location = new Point(18, 78);
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.RowHeadersVisible = false;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(544, 344);
            dgvVehiculos.TabIndex = 2;
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(71, 85, 105);
            lblTotal.Location = new Point(18, 434);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(150, 15);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Vehículos registrados: 0";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // FormVehiculos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 540);
            Controls.Add(panelListado);
            Controls.Add(panelFormulario);
            Controls.Add(panelEncabezado);
            MinimumSize = new Size(800, 520);
            Name = "FormVehiculos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Vehículos";
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            panelFormulario.ResumeLayout(false);
            panelFormulario.PerformLayout();
            panelListado.ResumeLayout(false);
            panelListado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelEncabezado = null!;
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Panel panelFormulario = null!;
        private Label lblSeleccion = null!;
        private Label lblPlaca = null!;
        private TextBox txtPlaca = null!;
        private Label lblTipo = null!;
        private ComboBox cmbTipo = null!;
        private Label lblPropietario = null!;
        private TextBox txtPropietario = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private Button btnLimpiar = null!;
        private Panel panelListado = null!;
        private Label lblBuscar = null!;
        private TextBox txtBuscar = null!;
        private DataGridView dgvVehiculos = null!;
        private Label lblTotal = null!;
        private ErrorProvider errorProvider = null!;
    }
}
