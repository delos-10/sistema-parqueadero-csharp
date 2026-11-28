namespace Parqueadero.Escritorio
{
    partial class FormPrincipal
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
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            panelContenido = new Panel();
            btnSalir = new Button();
            btnReportes = new Button();
            btnIngresos = new Button();
            btnVehiculos = new Button();
            lblInstruccion = new Label();
            panelPie = new Panel();
            lblEquipo = new Label();
            lblEstadoBd = new Label();
            panelEncabezado.SuspendLayout();
            panelContenido.SuspendLayout();
            panelPie.SuspendLayout();
            SuspendLayout();
            // 
            // panelEncabezado
            // 
            panelEncabezado.BackColor = Color.FromArgb(30, 41, 59);
            panelEncabezado.Controls.Add(lblSubtitulo);
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Size = new Size(560, 95);
            panelEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(28, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(375, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Gestión de Parqueadero";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubtitulo.Location = new Point(30, 56);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(360, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Menú principal · Arquitectura en capas (C# / EF Core / SQLite)";
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.FromArgb(241, 245, 249);
            panelContenido.Controls.Add(btnSalir);
            panelContenido.Controls.Add(btnReportes);
            panelContenido.Controls.Add(btnIngresos);
            panelContenido.Controls.Add(btnVehiculos);
            panelContenido.Controls.Add(lblInstruccion);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 95);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(560, 325);
            panelContenido.TabIndex = 1;
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblInstruccion.ForeColor = Color.FromArgb(51, 65, 85);
            lblInstruccion.Location = new Point(32, 22);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(290, 19);
            lblInstruccion.TabIndex = 0;
            lblInstruccion.Text = "Selecciona el módulo al que deseas ingresar:";
            // 
            // btnVehiculos
            // 
            btnVehiculos.BackColor = Color.FromArgb(37, 99, 235);
            btnVehiculos.Cursor = Cursors.Hand;
            btnVehiculos.FlatAppearance.BorderSize = 0;
            btnVehiculos.FlatStyle = FlatStyle.Flat;
            btnVehiculos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnVehiculos.ForeColor = Color.White;
            btnVehiculos.Location = new Point(32, 58);
            btnVehiculos.Name = "btnVehiculos";
            btnVehiculos.Size = new Size(496, 52);
            btnVehiculos.TabIndex = 1;
            btnVehiculos.Text = "Gestión de Vehículos";
            btnVehiculos.UseVisualStyleBackColor = false;
            btnVehiculos.Click += btnVehiculos_Click;
            // 
            // btnIngresos
            // 
            btnIngresos.BackColor = Color.FromArgb(15, 118, 110);
            btnIngresos.Cursor = Cursors.Hand;
            btnIngresos.FlatAppearance.BorderSize = 0;
            btnIngresos.FlatStyle = FlatStyle.Flat;
            btnIngresos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIngresos.ForeColor = Color.White;
            btnIngresos.Location = new Point(32, 124);
            btnIngresos.Name = "btnIngresos";
            btnIngresos.Size = new Size(496, 52);
            btnIngresos.TabIndex = 2;
            btnIngresos.Text = "Control de Ingresos y Salidas";
            btnIngresos.UseVisualStyleBackColor = false;
            btnIngresos.Click += btnIngresos_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(79, 70, 229);
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(32, 190);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(496, 52);
            btnReportes.TabIndex = 3;
            btnReportes.Text = "Reportes e Informes LINQ";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(226, 232, 240);
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSalir.ForeColor = Color.FromArgb(51, 65, 85);
            btnSalir.Location = new Point(388, 262);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(140, 38);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // panelPie
            // 
            panelPie.BackColor = Color.FromArgb(226, 232, 240);
            panelPie.Controls.Add(lblEquipo);
            panelPie.Controls.Add(lblEstadoBd);
            panelPie.Dock = DockStyle.Bottom;
            panelPie.Location = new Point(0, 420);
            panelPie.Name = "panelPie";
            panelPie.Size = new Size(560, 40);
            panelPie.TabIndex = 2;
            // 
            // lblEstadoBd
            // 
            lblEstadoBd.AutoSize = true;
            lblEstadoBd.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblEstadoBd.ForeColor = Color.FromArgb(51, 65, 85);
            lblEstadoBd.Location = new Point(16, 12);
            lblEstadoBd.Name = "lblEstadoBd";
            lblEstadoBd.Size = new Size(180, 15);
            lblEstadoBd.TabIndex = 0;
            lblEstadoBd.Text = "Base de datos SQLite lista";
            // 
            // lblEquipo
            // 
            lblEquipo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEquipo.AutoSize = true;
            lblEquipo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblEquipo.ForeColor = Color.FromArgb(100, 116, 139);
            lblEquipo.Location = new Point(350, 12);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(195, 15);
            lblEquipo.TabIndex = 1;
            lblEquipo.Text = "Juan de los Rios · Sebastián · Kleider";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 460);
            Controls.Add(panelContenido);
            Controls.Add(panelPie);
            Controls.Add(panelEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestión de Parqueadero";
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            panelContenido.ResumeLayout(false);
            panelContenido.PerformLayout();
            panelPie.ResumeLayout(false);
            panelPie.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel panelContenido;
        private Label lblInstruccion;
        private Button btnVehiculos;
        private Button btnIngresos;
        private Button btnReportes;
        private Button btnSalir;
        private Panel panelPie;
        private Label lblEstadoBd;
        private Label lblEquipo;
    }
}
