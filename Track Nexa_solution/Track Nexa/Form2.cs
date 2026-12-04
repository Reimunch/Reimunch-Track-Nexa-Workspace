using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Track_Nexa
{
    public partial class Form2 : Form
    {
        private readonly bool _esAdministrador;

        public Form2()
            : this(false)
        {
        }

        public Form2(bool esAdministrador)
        {
            _esAdministrador = esAdministrador;
            InitializeComponent();
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            Modificar_registro_btn.Enabled = _esAdministrador;
            Eliminar_registro_btn.Enabled = _esAdministrador;
            await CargarClientesAsync();
        }

        private async Task CargarClientesAsync()
        {
            const string sql = """
                SELECT ClienteID,
                       Correo_cliente,
                       Nombre_completo,
                       Rut,
                       Telefono
                FROM Clientes
                ORDER BY Nombre_completo;
                """;

            try
            {
                await using SqlConnection conexion =
                    new(DatabaseConfiguration.ConnectionString);
                await using SqlCommand comando = new(sql, conexion);

                await conexion.OpenAsync();
                DataTable tablaClientes = new();

                await using SqlDataReader lector = await comando.ExecuteReaderAsync();
                tablaClientes.Load(lector);

                bindingSource1.DataSource = tablaClientes;
                dataGridViewClientes.DataSource = bindingSource1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"No se pudieron cargar los clientes:\n\n{ex.Message}",
                    "Error de base de datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dataGridViewClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewClientes.CurrentRow is not DataGridViewRow fila ||
                fila.Cells["ClienteID"].Value is null)
            {
                return;
            }

            correo_box_f2.Text = fila.Cells["Correo_cliente"].Value?.ToString() ?? string.Empty;
            box_nombre_f2.Text = fila.Cells["Nombre_completo"].Value?.ToString() ?? string.Empty;
            box_rut_f2.Text = fila.Cells["Rut"].Value?.ToString() ?? string.Empty;
            box_telefono_f2.Text = fila.Cells["Telefono"].Value?.ToString() ?? string.Empty;
        }

        private int? ObtenerClienteSeleccionado()
        {
            if (dataGridViewClientes.CurrentRow?.Cells["ClienteID"].Value is null)
            {
                return null;
            }

            return Convert.ToInt32(dataGridViewClientes.CurrentRow.Cells["ClienteID"].Value);
        }

        private void Reg_cliente_label_f2_Click(object sender, EventArgs e)
        {

        }

        private void sub_label_f2_Click(object sender, EventArgs e)
        {

        }

        private void Label_correo_f2_Click(object sender, EventArgs e)
        {

        }

        private void correo_box_f2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label_nombre_f2_Click(object sender, EventArgs e)
        {

        }

        private void box_nombre_f2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label_rut_f2_Click(object sender, EventArgs e)
        {

        }

        private void box_rut_f2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label_telefono_f2_Click(object sender, EventArgs e)
        {

        }

        private void box_telefono_f2_TextChanged(object sender, EventArgs e)
        {

        }

        private async void guardar_cliente_btn_f2_Click(object sender, EventArgs e)
        {
            string correo = correo_box_f2.Text.Trim();
            string nombre = box_nombre_f2.Text.Trim();
            string rut = box_rut_f2.Text.Trim();
            string telefono = box_telefono_f2.Text.Trim();

            if (string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(rut) ||
                string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show(
                    "Completa todos los campos obligatorios.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            guardar_cliente_btn_f2.Enabled = false;

            try
            {
                await using SqlConnection conexion = new(DatabaseConfiguration.ConnectionString);
                await conexion.OpenAsync();
                await using SqlTransaction transaccion =
                    (SqlTransaction)await conexion.BeginTransactionAsync(IsolationLevel.Serializable);

                const string sql = """
                    INSERT INTO Clientes
                        (ClienteID, Correo_cliente, Nombre_completo, Rut, Telefono)
                    SELECT ISNULL(MAX(ClienteID), 0) + 1,
                           @Correo, @Nombre, @Rut, @Telefono
                    FROM Clientes WITH (UPDLOCK, HOLDLOCK);
                    """;

                await using SqlCommand comando = new(sql, conexion, transaccion);
                comando.Parameters.Add("@Correo", System.Data.SqlDbType.VarChar, 100).Value = correo;
                comando.Parameters.Add("@Nombre", System.Data.SqlDbType.VarChar, 100).Value = nombre;
                comando.Parameters.Add("@Rut", System.Data.SqlDbType.VarChar, 12).Value = rut;
                comando.Parameters.Add("@Telefono", System.Data.SqlDbType.VarChar, 15).Value = telefono;

                await comando.ExecuteNonQueryAsync();
                await transaccion.CommitAsync();

                MessageBox.Show(
                    "El cliente se registró correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();
                await CargarClientesAsync();
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                MessageBox.Show(
                    "El correo electrónico o el RUT ya están registrados.",
                    "Cliente duplicado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"No se pudo guardar el cliente:\n\n{ex.Message}",
                    "Error de base de datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                guardar_cliente_btn_f2.Enabled = true;
            }
        }

        private void cancelar_cliente_btn_f2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void Modificar_registro_btn_Click(object sender, EventArgs e)
        {
            if (!_esAdministrador)
            {
                return;
            }

            int? clienteId = ObtenerClienteSeleccionado();
            if (clienteId is null)
            {
                MessageBox.Show("Selecciona un cliente para modificar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(correo_box_f2.Text) ||
                string.IsNullOrWhiteSpace(box_nombre_f2.Text) ||
                string.IsNullOrWhiteSpace(box_rut_f2.Text) ||
                string.IsNullOrWhiteSpace(box_telefono_f2.Text))
            {
                MessageBox.Show("Completa todos los campos obligatorios.");
                return;
            }

            const string sql = """
                UPDATE Clientes
                SET Correo_cliente = @Correo,
                    Nombre_completo = @Nombre,
                    Rut = @Rut,
                    Telefono = @Telefono
                WHERE ClienteID = @ClienteID;
                """;

            try
            {
                await using SqlConnection conexion =
                    new(DatabaseConfiguration.ConnectionString);
                await using SqlCommand comando = new(sql, conexion);
                comando.Parameters.Add("@Correo", SqlDbType.VarChar, 100).Value = correo_box_f2.Text.Trim();
                comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = box_nombre_f2.Text.Trim();
                comando.Parameters.Add("@Rut", SqlDbType.VarChar, 12).Value = box_rut_f2.Text.Trim();
                comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = box_telefono_f2.Text.Trim();
                comando.Parameters.Add("@ClienteID", SqlDbType.Int).Value = clienteId.Value;

                await conexion.OpenAsync();
                await comando.ExecuteNonQueryAsync();
                await CargarClientesAsync();
                MessageBox.Show("El cliente se modificó correctamente.");
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                MessageBox.Show("El correo electrónico o el RUT ya están registrados.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"No se pudo modificar el cliente:\n\n{ex.Message}");
            }
        }

        private async void Eliminar_registro_btn_Click(object sender, EventArgs e)
        {
            if (!_esAdministrador)
            {
                return;
            }

            int? clienteId = ObtenerClienteSeleccionado();
            if (clienteId is null)
            {
                MessageBox.Show("Selecciona un cliente para eliminar.");
                return;
            }

            DialogResult confirmar = MessageBox.Show(
                "¿Seguro que deseas eliminar el cliente seleccionado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmar != DialogResult.Yes)
            {
                return;
            }

            const string sql = "DELETE FROM Clientes WHERE ClienteID = @ClienteID;";

            try
            {
                await using SqlConnection conexion =
                    new(DatabaseConfiguration.ConnectionString);
                await using SqlCommand comando = new(sql, conexion);
                comando.Parameters.Add("@ClienteID", SqlDbType.Int).Value = clienteId.Value;

                await conexion.OpenAsync();
                await comando.ExecuteNonQueryAsync();
                LimpiarCampos();
                await CargarClientesAsync();
                MessageBox.Show("El cliente se eliminó correctamente.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"No se pudo eliminar el cliente:\n\n{ex.Message}");
            }
        }

        private void LimpiarCampos()
        {
            correo_box_f2.Clear();
            box_nombre_f2.Clear();
            box_rut_f2.Clear();
            box_telefono_f2.Clear();
        }

        private void Ver_Clientes_btn_Click(object sender, EventArgs e)
        {
            using Form3 Ver_clientes = new();
            Ver_clientes.ShowDialog(this);
        }
    }
}
