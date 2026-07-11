using System;
using System.Windows.Forms;

namespace RegistroComputadorasMEspana
{
    public partial class frmRegistroDeComputadoras : Form
    {
        public frmRegistroDeComputadoras()
        {
            InitializeComponent();

            // Si prefieres no usar el diseñador para asociar los eventos,
            // puedes dejar estas líneas. Si ya los asociaste desde las Propiedades
            // (pestaña del rayo), bórralas para evitar que se disparen dos veces.
            this.Load += frmRegistroDeComputadoras_Load;
            btnGuardar.Click += btnGuardar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void frmRegistroDeComputadoras_Load(object? sender, EventArgs e)
        {
            CargarComboBoxes();
            dtpIngreso.Value = DateTime.Now;
        }

        private void CargarComboBoxes()
        {
            cmbMarca.Items.Clear();
            cmbMarca.Items.AddRange(new string[] { "HP", "Dell", "Lenovo", "Asus", "Acer", "Apple", "Otro" });

            cmbTipoDeEquipo.Items.Clear();
            cmbTipoDeEquipo.Items.AddRange(new string[] { "Laptop", "Escritorio", "All in One", "Servidor" });

            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new string[] { "En Reparación", "Reparado", "Entregado", "Pendiente de Diagnóstico" });
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            if (RepositorioComputadoras.ExisteCodigo(txtCodigo.Text.Trim()))
            {
                MessageBox.Show("Ya existe un equipo registrado con ese código.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Computadora nueva = ObtenerDatosDelFormulario();
            RepositorioComputadoras.Agregar(nueva);

            MessageBox.Show("Equipo guardado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpiar();
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingresa el código del equipo a buscar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Computadora encontrada = RepositorioComputadoras.BuscarPorCodigo(txtCodigo.Text.Trim());

            if (encontrada == null)
            {
                MessageBox.Show("No se encontró ningún equipo con ese código.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MostrarDatosEnFormulario(encontrada);
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            Computadora actualizada = ObtenerDatosDelFormulario();
            bool actualizado = RepositorioComputadoras.Actualizar(txtCodigo.Text.Trim(), actualizada);

            if (actualizado)
                MessageBox.Show("Equipo actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("No se encontró ningún equipo con ese código para actualizar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingresa el código del equipo a eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Seguro que deseas eliminar este equipo?", "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            bool eliminado = RepositorioComputadoras.Eliminar(txtCodigo.Text.Trim());

            if (eliminado)
            {
                MessageBox.Show("Equipo eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se encontró ningún equipo con ese código.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show(
                "¿Deseas salir del formulario?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
                this.Close();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("El código del equipo es obligatorio.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cmbMarca.Text))
            {
                MessageBox.Show("Selecciona o ingresa la marca del equipo.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMarca.Focus();
                return false;
            }

            if (cmbTipoDeEquipo.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona el tipo de equipo.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTipoDeEquipo.Focus();
                return false;
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona el estado del equipo.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtCosto.Text) && !decimal.TryParse(txtCosto.Text, out _))
            {
                MessageBox.Show("El costo estimado debe ser un valor numérico.", "Dato inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCosto.Focus();
                return false;
            }

            return true;
        }

        private Computadora ObtenerDatosDelFormulario()
        {
            decimal costo;
            decimal.TryParse(txtCosto.Text.Trim(), out costo);

            return new Computadora
            {
                Codigo = txtCodigo.Text.Trim(),
                Cliente = txtCliente.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Marca = cmbMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Serie = txtSerie.Text.Trim(),
                FechaIngreso = dtpIngreso.Value,
                Tipo = cmbTipoDeEquipo.Text.Trim(),
                Estado = cmbEstado.Text.Trim(),
                Costo = costo,
                Observaciones = txtObservaciones.Text.Trim()
            };
        }

        private void MostrarDatosEnFormulario(Computadora c)
        {
            txtCodigo.Text = c.Codigo;
            txtCliente.Text = c.Cliente;
            txtTelefono.Text = c.Telefono;
            cmbMarca.Text = c.Marca;
            txtModelo.Text = c.Modelo;
            txtSerie.Text = c.Serie;
            dtpIngreso.Value = c.FechaIngreso;
            cmbTipoDeEquipo.Text = c.Tipo;
            cmbEstado.Text = c.Estado;
            txtCosto.Text = c.Costo.ToString();
            txtObservaciones.Text = c.Observaciones;
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtCliente.Clear();
            txtTelefono.Clear();
            cmbMarca.SelectedIndex = -1;
            cmbMarca.Text = string.Empty;
            txtModelo.Clear();
            txtSerie.Clear();
            dtpIngreso.Value = DateTime.Now;
            cmbTipoDeEquipo.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;
            txtCosto.Clear();
            txtObservaciones.Clear();
            txtCodigo.Focus();
        }
    }
}