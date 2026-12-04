using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Track_Nexa
{
    public partial class Form7 : Form
    {
        private readonly bool _esAdministrador;

        public Form7()
            : this(false)
        {
        }

        public Form7(bool esAdministrador)
        {
            _esAdministrador = esAdministrador;
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Estética_label_Click(object sender, EventArgs e)
        {

        }

        private void Inicio_btn_Click(object sender, EventArgs e)
        {

        }

        private void Clientes_btn_Click(object sender, EventArgs e)
        {
            using Form2 formularioClientes = new(_esAdministrador);
            formularioClientes.ShowDialog(this);
        }

        private void Agenda_btn_Click(object sender, EventArgs e)
        {

        }

        private void Servicios_btn_Click(object sender, EventArgs e)
        {

        }

        private void Reportes_btn_Click(object sender, EventArgs e)
        {

        }
    }
}
