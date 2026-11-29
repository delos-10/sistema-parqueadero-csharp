namespace Parqueadero.Escritorio
{
    partial class FormReportes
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
            panelEncabezado = new Panel();
            btnActualizar = new Button();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            panelContenido = new Panel();
            btnCerrar = new Button();
            dgvRecaudoTipo = new DataGridView();
            lblResumenRecaudo = new Label();
            dgvActivos = new DataGridView();
            lblConteoActivos = new Label();
            panelCardRecaudo = new Panel();
            lblValorRecaudo = new Label();
            lblTituloRecaudo = new Label();
            panelCardFinalizados = new Panel();
            lblValorFinalizados = new Label();
            lblTituloFinalizados = new Label();
            panelCardActivos = new Panel();
            lblValorActivos = new Label();
            lblTituloActivos = new Label();
            panelEncabezado.SuspendLayout();
            panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecaudoTipo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvActivos).BeginInit();
            panelCardRecaudo.SuspendLayout();
            panelCardFinalizados.SuspendLayout();
            panelCardActivos.SuspendLayout();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(79, 70, 229);
            panelEncabezado.Controls.Add(btnActualizar);
            panelEncabezado.Controls.Add(lblSubtitulo);
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(920, 74);
            panelEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(22, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(255, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reportes e Informes LINQ";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.FromArgb(224, 231, 255);
            lblSubtitulo.Location = new Point(24, 44);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(455, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Consultas en tiempo real sobre ingresos activos y recaudo agrupado por tipo";
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualizar.BackColor = Color.White;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.FromArgb(79, 70, 229);
            btnActualizar.Location = new Point(748, 20);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(150, 34);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar reportes";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.FromArgb(241, 245, 249);
            panelContenido.Controls.Add(btnCerrar);
            panelContenido.Controls.Add(dgvRecaudoTipo);
            panelContenido.Controls.Add(lblResumenRecaudo);
            panelContenido.Controls.Add(dgvActivos);
            panelContenido.Controls.Add(lblConteoActivos);
            panelContenido.Controls.Add(panelCardRecaudo);
            panelContenido.Controls.Add(panelCardFinalizados);
            panelContenido.Controls.Add(panelCardActivos);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 74);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(920, 526);
            panelContenido.TabIndex = 1;
            // 
            // panelCardActivos
            // 
            panelCardActivos.BackColor = Color.White;
            panelCardActivos.Controls.Add(lblValorActivos);
            panelCardActivos.Controls.Add(lblTituloActivos);
            panelCardActivos.Location = new Point(22, 16);
            panelCardActivos.Name = "panelCardActivos";
            panelCardActivos.Size = new Size(278, 78);
            panelCardActivos.TabIndex = 0;
            // 
            // lblTituloActivos
            // 
            lblTituloActivos.AutoSize = true;
            lblTituloActivos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloActivos.ForeColor = Color.FromArgb(100, 116, 139);
            lblTituloActivos.Location = new Point(16, 12);
            lblTituloActivos.Name = "lblTituloActivos";
            lblTituloActivos.Size = new Size(170, 15);
            lblTituloActivos.TabIndex = 0;
            lblTituloActivos.Text = "VEHÍCULOS EN PARQUEADERO";
            // 
            // lblValorActivos
            // 
            lblValorActivos.AutoSize = true;
            lblValorActivos.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValorActivos.ForeColor = Color.FromArgb(37, 99, 235);
            lblValorActivos.Location = new Point(14, 32);
            lblValorActivos.Name = "lblValorActivos";
            lblValorActivos.Size = new Size(30, 37);
            lblValorActivos.TabIndex = 1;
            lblValorActivos.Text = "0";
            // 
            // panelCardFinalizados
            // 
            panelCardFinalizados.BackColor = Color.White;
            panelCardFinalizados.Controls.Add(lblValorFinalizados);
            panelCardFinalizados.Controls.Add(lblTituloFinalizados);
            panelCardFinalizados.Location = new Point(320, 16);
            panelCardFinalizados.Name = "panelCardFinalizados";
            panelCardFinalizados.Size = new Size(278, 78);
            panelCardFinalizados.TabIndex = 1;
            // 
            // lblTituloFinalizados
            // 
            lblTituloFinalizados.AutoSize = true;
            lblTituloFinalizados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloFinalizados.ForeColor = Color.FromArgb(100, 116, 139);
            lblTituloFinalizados.Location = new Point(16, 12);
            lblTituloFinalizados.Name = "lblTituloFinalizados";
            lblTituloFinalizados.Size = new Size(148, 15);
            lblTituloFinalizados.TabIndex = 0;
            lblTituloFinalizados.Text = "INGRESOS FINALIZADOS";
            // 
            // lblValorFinalizados
            // 
            lblValorFinalizados.AutoSize = true;
            lblValorFinalizados.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValorFinalizados.ForeColor = Color.FromArgb(79, 70, 229);
            lblValorFinalizados.Location = new Point(14, 32);
            lblValorFinalizados.Name = "lblValorFinalizados";
            lblValorFinalizados.Size = new Size(30, 37);
            lblValorFinalizados.TabIndex = 1;
            lblValorFinalizados.Text = "0";
            // 
            // panelCardRecaudo
            // 
            panelCardRecaudo.BackColor = Color.White;
            panelCardRecaudo.Controls.Add(lblValorRecaudo);
            panelCardRecaudo.Controls.Add(lblTituloRecaudo);
            panelCardRecaudo.Location = new Point(618, 16);
            panelCardRecaudo.Name = "panelCardRecaudo";
            panelCardRecaudo.Size = new Size(280, 78);
            panelCardRecaudo.TabIndex = 2;
            // 
            // lblTituloRecaudo
            // 
            lblTituloRecaudo.AutoSize = true;
            lblTituloRecaudo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloRecaudo.ForeColor = Color.FromArgb(100, 116, 139);
            lblTituloRecaudo.Location = new Point(16, 12);
            lblTituloRecaudo.Name = "lblTituloRecaudo";
            lblTituloRecaudo.Size = new Size(125, 15);
            lblTituloRecaudo.TabIndex = 0;
            lblTituloRecaudo.Text = "TOTAL RECAUDADO";
            // 
            // lblValorRecaudo
            // 
            lblValorRecaudo.AutoSize = true;
            lblValorRecaudo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValorRecaudo.ForeColor = Color.FromArgb(15, 118, 110);
            lblValorRecaudo.Location = new Point(14, 32);
            lblValorRecaudo.Name = "lblValorRecaudo";
            lblValorRecaudo.Size = new Size(45, 37);
            lblValorRecaudo.TabIndex = 1;
            lblValorRecaudo.Text = "$0";
            // 
            // lblConteoActivos
            // 
            lblConteoActivos.AutoSize = true;
            lblConteoActivos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConteoActivos.ForeColor = Color.FromArgb(30, 41, 59);
            lblConteoActivos.Location = new Point(22, 110);
            lblConteoActivos.Name = "lblConteoActivos";
            lblConteoActivos.Size = new Size(340, 19);
            lblConteoActivos.TabIndex = 3;
            lblConteoActivos.Text = "1. Vehículos en el parqueadero — Total activos: 0";
            // 
            // dgvActivos
            // 
            dgvActivos.AllowUserToAddRows = false;
            dgvActivos.AllowUserToDeleteRows = false;
            dgvActivos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvActivos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivos.BackgroundColor = Color.White;
            dgvActivos.BorderStyle = BorderStyle.None;
            dgvActivos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivos.Location = new Point(22, 134);
            dgvActivos.MultiSelect = false;
            dgvActivos.Name = "dgvActivos";
            dgvActivos.ReadOnly = true;
            dgvActivos.RowHeadersVisible = false;
            dgvActivos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivos.Size = new Size(876, 162);
            dgvActivos.TabIndex = 4;
            // 
            // lblResumenRecaudo
            // 
            lblResumenRecaudo.AutoSize = true;
            lblResumenRecaudo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResumenRecaudo.ForeColor = Color.FromArgb(30, 41, 59);
            lblResumenRecaudo.Location = new Point(22, 312);
            lblResumenRecaudo.Name = "lblResumenRecaudo";
            lblResumenRecaudo.Size = new Size(370, 19);
            lblResumenRecaudo.TabIndex = 5;
            lblResumenRecaudo.Text = "2. Resumen de recaudo por tipo de vehículo — Total: $0";
            // 
            // dgvRecaudoTipo
            // 
            dgvRecaudoTipo.AllowUserToAddRows = false;
            dgvRecaudoTipo.AllowUserToDeleteRows = false;
            dgvRecaudoTipo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecaudoTipo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecaudoTipo.BackgroundColor = Color.White;
            dgvRecaudoTipo.BorderStyle = BorderStyle.None;
            dgvRecaudoTipo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecaudoTipo.Location = new Point(22, 336);
            dgvRecaudoTipo.MultiSelect = false;
            dgvRecaudoTipo.Name = "dgvRecaudoTipo";
            dgvRecaudoTipo.ReadOnly = true;
            dgvRecaudoTipo.RowHeadersVisible = false;
            dgvRecaudoTipo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecaudoTipo.Size = new Size(876, 130);
            dgvRecaudoTipo.TabIndex = 6;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.BackColor = Color.FromArgb(226, 232, 240);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.FromArgb(51, 65, 85);
            btnCerrar.Location = new Point(768, 478);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(130, 34);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 600);
            Controls.Add(panelContenido);
            Controls.Add(panelEncabezado);
            MinimumSize = new Size(880, 560);
            Name = "FormReportes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reportes e Informes LINQ";
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            panelContenido.ResumeLayout(false);
            panelContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecaudoTipo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvActivos).EndInit();
            panelCardRecaudo.ResumeLayout(false);
            panelCardRecaudo.PerformLayout();
            panelCardFinalizados.ResumeLayout(false);
            panelCardFinalizados.PerformLayout();
            panelCardActivos.ResumeLayout(false);
            panelCardActivos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelEncabezado = null!;
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Button btnActualizar = null!;
        private Panel panelContenido = null!;
        private Panel panelCardActivos = null!;
        private Label lblTituloActivos = null!;
        private Label lblValorActivos = null!;
        private Panel panelCardFinalizados = null!;
        private Label lblTituloFinalizados = null!;
        private Label lblValorFinalizados = null!;
        private Panel panelCardRecaudo = null!;
        private Label lblTituloRecaudo = null!;
        private Label lblValorRecaudo = null!;
        private Label lblConteoActivos = null!;
        private DataGridView dgvActivos = null!;
        private Label lblResumenRecaudo = null!;
        private DataGridView dgvRecaudoTipo = null!;
        private Button btnCerrar = null!;
    }
}
