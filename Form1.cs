using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conjuntos
{
    public partial class Form1 : Form
    {
        Accesos control = new Accesos();
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nombre = txtEntrada.Text.Trim();

            if (control.RegistrarEntrada(nombre))
            {
                lstEntraron.Items.Add(nombre);
                txtEntrada.Clear();
            }
            else
            {
                MessageBox.Show("Ese usuario ya está registrado como asistente.");
            }
        }

        private void btnAgregarReg_Click(object sender, EventArgs e)
        {
            string nombre = txtRegistrado.Text.Trim();

            if (control.RegistrarUsuario(nombre))
            {
                lstRegistrados.Items.Add(nombre);
                txtRegistrado.Clear();
            }
            else
            {
                MessageBox.Show("Ese usuario ya está registrado.");
            }
        }

        private void btnResultados_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Clear();

            // 1. Total asistentes
            lstResultados.Items.Add(
                $"Total de asistentes: {control.TotalAsistentes()}"
            );

            // 2. Entraron sin registrarse
            lstResultados.Items.Add("\nEntraron sin estar registrados:");
            foreach (var usr in control.NoRegistrados())
                lstResultados.Items.Add(" - " + usr);

            // 3. Registrados que NO asistieron
            lstResultados.Items.Add("\nRegistrados que NO asistieron:");
            foreach (var usr in control.NoAsistieron())
                lstResultados.Items.Add(" - " + usr);
        }

        private void lstResultados_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
