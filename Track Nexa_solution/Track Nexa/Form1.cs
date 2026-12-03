using Microsoft.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Track_Nexa
{
    public partial class correo_label : Form
    {
        public correo_label()
        {
            InitializeComponent();
        }
        private async Task<bool> ValidarUsuarioAsync(string correo, string contrasena)
        {
            const string sql = """
        SELECT COUNT(1)
        FROM Usuarios
        WHERE Correo = @Correo
          AND Contrasena = @Contrasena;
        """;

            await using SqlConnection conexion = new SqlConnection(DatabaseConfiguration.ConnectionString);
            await conexion.OpenAsync();

            await using SqlCommand comando = new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("@Correo", correo);
            comando.Parameters.AddWithValue("@Contrasena", contrasena);

            int cantidad = Convert.ToInt32(await comando.ExecuteScalarAsync());

            return cantidad > 0;
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                await using SqlConnection conexion =
                    new SqlConnection(DatabaseConfiguration.ConnectionString);

                await conexion.OpenAsync();

                MessageBox.Show(
                    "La conexión a la base de datos fue exitosa.",
                    "Conexión correcta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    $"No se pudo conectar a la base de datos:\n\n{ex.Message}",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Title_label_Click(object sender, EventArgs e)
        {

        }

        private void sub_label1_Click(object sender, EventArgs e)
        {

        }

        private void sub_label2_Click(object sender, EventArgs e)
        {

        }

        private void correo_box_TextChanged(object sender, EventArgs e)
        {

        }

        private void Contra_label_Click(object sender, EventArgs e)
        {

        }

        private void contra_box_TextChanged(object sender, EventArgs e)
        {

        }

        private async void ingreso_btn_Click(object sender, EventArgs e)
        {
            bool usuarioValido = await ValidarUsuarioAsync(
                correo_box.Text,
                contra_box.Text);

            if (usuarioValido)
            {
                MessageBox.Show("Inicio de sesión correcto.");
            }
            else
            {
                MessageBox.Show("Correo o contraseña incorrectos.");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using Form2 formularioClientes = new();
            formularioClientes.ShowDialog(this);
        }
    }
}
