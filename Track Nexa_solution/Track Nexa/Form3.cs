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
    public partial class Form3 : Form
    {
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

                await using SqlDataReader lector =
                    await comando.ExecuteReaderAsync();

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
        public Form3()
        {
            InitializeComponent();
        }

        private async void Form3_Load(object sender, EventArgs e)
        {
            await CargarClientesAsync();
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
