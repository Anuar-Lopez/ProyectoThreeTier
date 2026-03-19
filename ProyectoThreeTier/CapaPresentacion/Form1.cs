using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion

{
    
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        BLLUsuario objeto = new BLLUsuario();
        int idSeleccionado = 0;

        private void MostrarUsuarios()
        {
            dataGridView1.DataSource = objeto.View();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MostrarUsuarios();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            objeto.Create(
                txtUsuario.Text,
                txtContrasena.Text,
                Convert.ToInt32(txtIntentos.Text),
                Convert.ToDouble(txtNivelSeg.Text),
                Convert.ToDateTime(txtFecha.Text)
            );

            MostrarUsuarios();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }

            objeto.Update(
                txtUsuario.Text,
                txtContrasena.Text,
                Convert.ToInt32(txtIntentos.Text),
                Convert.ToDouble(txtNivelSeg.Text),
                Convert.ToDateTime(txtFecha.Text),
                idSeleccionado

            );
            
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            MessageBox.Show("Actualizado correctamente");

            MostrarUsuarios();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }

            objeto.Delete(idSeleccionado);

            MessageBox.Show("Eliminado correctamente");

            MostrarUsuarios();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                idSeleccionado = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

                txtUsuario.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtContrasena.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                txtIntentos.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                txtNivelSeg.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                txtFecha.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            }
        }
    }
}
