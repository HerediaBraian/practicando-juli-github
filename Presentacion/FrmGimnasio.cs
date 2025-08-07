using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TUP_PI_EF_GIMNASIO.Datos;

//CURSO – LEGAJO – APELLIDO – NOMBRE


namespace TUP_PI_EF_GIMNASIO.Presentacion
{
    public partial class FrmGimnasio : Form
    {
        private string cadenaConexion = @"Data Source=DESKTOP-KEBPLR9\SQLEXPRESS;Initial Catalog=GimnasioEscalada;Integrated Security=True;Encrypt=False";
        private AccesoDatos accesoDatos = new AccesoDatos();
        public FrmGimnasio()
        {
            InitializeComponent();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string consultasql = "SELECT idReserva, cliente, m.nombreModalidad, nivelDificultad, fechaReserva " +
                     "FROM Reservas r JOIN Modalidades m ON r.modalidad = m.idModalidad"; 
            if (!string.IsNullOrEmpty(txtCliente.Text))
            {
                consultasql += " WHERE cliente LIKE '%" + txtCliente.Text + "%'";

            }
            // Consulta a la base de datos
            DataTable dataTable = accesoDatos.ConsultarBD(consultasql);
            dgvCompetidores.Rows.Clear();
            foreach (DataRow fila in dataTable.Rows)
            {
                
                dgvCompetidores.Rows.Add(fila[0], fila[1], fila[2], fila[3], fila[4]);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            FrmReserva frm = new FrmReserva();
            frm.ShowDialog();
        }
    }
}
