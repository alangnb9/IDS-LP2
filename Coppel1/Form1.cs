using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coppel1
{
    public partial class Form1 : Form
    {
        private UNIDataSet datos;

        private UNIDataSetTableAdapters.EmpleadoTableAdapter empleadoTA;
        private UNIDataSetTableAdapters.CentroTableAdapter centroTA;
        private UNIDataSetTableAdapters.PuestoTableAdapter puestoTA;
        private UNIDataSetTableAdapters.DirectivoTableAdapter directivoTA;
        public Form1()
        {
            InitializeComponent();
            datos = new UNIDataSet();
            empleadoTA = new UNIDataSetTableAdapters.EmpleadoTableAdapter();
            centroTA = new UNIDataSetTableAdapters.CentroTableAdapter();
            puestoTA = new UNIDataSetTableAdapters.PuestoTableAdapter();
            directivoTA = new UNIDataSetTableAdapters.DirectivoTableAdapter();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                empleadoTA.Fill(datos.Empleado);
                centroTA.Fill(datos.Centro);
                puestoTA.Fill(datos.Puesto);
                directivoTA.Fill(datos.Directivo);
                dgvEmpleado.DataSource = datos.Empleado;
                dgvCentro.DataSource = datos.Centro;
                dgvPuesto.DataSource = datos.Puesto;
                dgvDirectivo.DataSource = datos.Directivo;
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los datos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
