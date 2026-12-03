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
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
<<<<<<< Updated upstream
=======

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

                Close();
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
>>>>>>> Stashed changes
    }
}
