namespace RegistroComputadorasMEspana
{
    partial class frmRegistroDeComputadoras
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistroDeComputadoras));
            lblCódigoEquipo = new Label();
            txtCodigo = new TextBox();
            txtCliente = new TextBox();
            lblTeléfono = new Label();
            txtTelefono = new TextBox();
            lblModelo = new Label();
            lblFechaDeIngreso = new Label();
            lblEstado = new Label();
            lblObservaciones = new Label();
            dtpIngreso = new DateTimePicker();
            cmbTipoDeEquipo = new ComboBox();
            cmbEstado = new ComboBox();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            btnBuscar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnSalir = new Button();
            lblCliente = new Label();
            lblMarca = new Label();
            lblNumeroSerie = new Label();
            lblTipoEquipo = new Label();
            lblCostoEstimado = new Label();
            cmbMarca = new ComboBox();
            txtModelo = new TextBox();
            txtSerie = new TextBox();
            txtCosto = new TextBox();
            txtObservaciones = new RichTextBox();
            SuspendLayout();
            // 
            // lblCódigoEquipo
            // 
            lblCódigoEquipo.AutoSize = true;
            lblCódigoEquipo.Location = new Point(137, 26);
            lblCódigoEquipo.Name = "lblCódigoEquipo";
            lblCódigoEquipo.Size = new Size(89, 15);
            lblCódigoEquipo.TabIndex = 0;
            lblCódigoEquipo.Text = "Código Equipo:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(137, 49);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(139, 23);
            txtCodigo.TabIndex = 1;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(409, 49);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(100, 23);
            txtCliente.TabIndex = 3;
            // 
            // lblTeléfono
            // 
            lblTeléfono.AutoSize = true;
            lblTeléfono.Location = new Point(137, 91);
            lblTeléfono.Name = "lblTeléfono";
            lblTeléfono.Size = new Size(58, 15);
            lblTeléfono.TabIndex = 2;
            lblTeléfono.Text = "Teléfono: ";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(137, 109);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(139, 23);
            txtTelefono.TabIndex = 7;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(409, 155);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 6;
            lblModelo.Text = "Modelo:";
            // 
            // lblFechaDeIngreso
            // 
            lblFechaDeIngreso.AutoSize = true;
            lblFechaDeIngreso.Location = new Point(409, 221);
            lblFechaDeIngreso.Name = "lblFechaDeIngreso";
            lblFechaDeIngreso.Size = new Size(100, 15);
            lblFechaDeIngreso.TabIndex = 8;
            lblFechaDeIngreso.Text = "Fecha De Ingreso:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(409, 287);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 9;
            lblEstado.Text = "Estado:";
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(344, 352);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(90, 15);
            lblObservaciones.TabIndex = 10;
            lblObservaciones.Text = "Observaciones: ";
            // 
            // dtpIngreso
            // 
            dtpIngreso.Location = new Point(409, 239);
            dtpIngreso.Name = "dtpIngreso";
            dtpIngreso.Size = new Size(247, 23);
            dtpIngreso.TabIndex = 11;
            // 
            // cmbTipoDeEquipo
            // 
            cmbTipoDeEquipo.FormattingEnabled = true;
            cmbTipoDeEquipo.Items.AddRange(new object[] { "Laptop", "", "Computadora de Escritorio", "", "All In One", "", "Mini PC", "", "Servidor" });
            cmbTipoDeEquipo.Location = new Point(137, 305);
            cmbTipoDeEquipo.Name = "cmbTipoDeEquipo";
            cmbTipoDeEquipo.Size = new Size(247, 23);
            cmbTipoDeEquipo.TabIndex = 12;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Recibido", "", "En Diagnóstico", "", "En Reparación", "", "Esperando Repuestos", "", "Reparado", "", "Entregado" });
            cmbEstado.Location = new Point(409, 305);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(247, 23);
            cmbEstado.TabIndex = 13;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(192, 192, 0);
            btnGuardar.ForeColor = Color.Black;
            btnGuardar.Location = new Point(127, 573);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(255, 128, 255);
            btnLimpiar.Location = new Point(229, 573);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.Silver;
            btnBuscar.Location = new Point(333, 573);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 16;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(128, 128, 255);
            btnActualizar.Location = new Point(437, 573);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 17;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(537, 573);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Cyan;
            btnSalir.Location = new Point(638, 573);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 19;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(409, 26);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(47, 15);
            lblCliente.TabIndex = 20;
            lblCliente.Text = "Cliente:";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(137, 155);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 21;
            lblMarca.Text = "Marca:";
            // 
            // lblNumeroSerie
            // 
            lblNumeroSerie.AutoSize = true;
            lblNumeroSerie.Location = new Point(137, 221);
            lblNumeroSerie.Name = "lblNumeroSerie";
            lblNumeroSerie.Size = new Size(82, 15);
            lblNumeroSerie.TabIndex = 22;
            lblNumeroSerie.Text = "Número Serie:";
            // 
            // lblTipoEquipo
            // 
            lblTipoEquipo.AutoSize = true;
            lblTipoEquipo.Location = new Point(137, 287);
            lblTipoEquipo.Name = "lblTipoEquipo";
            lblTipoEquipo.Size = new Size(73, 15);
            lblTipoEquipo.TabIndex = 23;
            lblTipoEquipo.Text = "Tipo Equipo:";
            // 
            // lblCostoEstimado
            // 
            lblCostoEstimado.AutoSize = true;
            lblCostoEstimado.Location = new Point(137, 352);
            lblCostoEstimado.Name = "lblCostoEstimado";
            lblCostoEstimado.Size = new Size(93, 15);
            lblCostoEstimado.TabIndex = 24;
            lblCostoEstimado.Text = "Costo Estimado:";
            // 
            // cmbMarca
            // 
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Items.AddRange(new object[] { "Lenovo", "", "HP", "", "Dell", "", "Asus", "", "Acer", "", "MSI", "", "Apple", "", "Samsung", "", "Toshiba" });
            cmbMarca.Location = new Point(137, 173);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(247, 23);
            cmbMarca.TabIndex = 25;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(409, 173);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(183, 23);
            txtModelo.TabIndex = 26;
            // 
            // txtSerie
            // 
            txtSerie.Location = new Point(137, 239);
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(139, 23);
            txtSerie.TabIndex = 27;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(137, 370);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(100, 23);
            txtCosto.TabIndex = 28;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(344, 370);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(312, 117);
            txtObservaciones.TabIndex = 29;
            txtObservaciones.Text = "";
            // 
            // frmRegistroDeComputadoras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 690);
            Controls.Add(txtObservaciones);
            Controls.Add(txtCosto);
            Controls.Add(txtSerie);
            Controls.Add(txtModelo);
            Controls.Add(cmbMarca);
            Controls.Add(lblCostoEstimado);
            Controls.Add(lblTipoEquipo);
            Controls.Add(lblNumeroSerie);
            Controls.Add(lblMarca);
            Controls.Add(lblCliente);
            Controls.Add(btnSalir);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnBuscar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbEstado);
            Controls.Add(cmbTipoDeEquipo);
            Controls.Add(dtpIngreso);
            Controls.Add(lblObservaciones);
            Controls.Add(lblEstado);
            Controls.Add(lblFechaDeIngreso);
            Controls.Add(txtTelefono);
            Controls.Add(lblModelo);
            Controls.Add(txtCliente);
            Controls.Add(lblTeléfono);
            Controls.Add(txtCodigo);
            Controls.Add(lblCódigoEquipo);
            ForeColor = Color.Black;
            Name = "frmRegistroDeComputadoras";
            Text = "RegistroDeComputadoras";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCódigoEquipo;
        private TextBox txtCodigo;
        private TextBox txtCliente;
        private Label lblTeléfono;
        private TextBox txtTelefono;
        private Label lblModelo;
        private Label lblFechaDeIngreso;
        private Label lblEstado;
        private Label lblObservaciones;
        private DateTimePicker dtpIngreso;
        private ComboBox cmbTipoDeEquipo;
        private ComboBox cmbEstado;
        private Button btnGuardar;
        private Button btnLimpiar;
        private Button btnBuscar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnSalir;
        private Label lblCliente;
        private Label lblMarca;
        private Label lblNumeroSerie;
        private Label lblTipoEquipo;
        private Label lblCostoEstimado;
        private ComboBox cmbMarca;
        private TextBox txtModelo;
        private TextBox txtSerie;
        private TextBox txtCosto;
        private RichTextBox txtObservaciones;
    }
}