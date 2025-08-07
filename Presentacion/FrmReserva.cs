using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TUP_PI_EF_GIMNASIO.Datos;

//CURSO – LEGAJO – APELLIDO – NOMBRE

//Cadena de Conexión: "Data Source=172.16.10.196;Initial Catalog=GimnasioEscalada;User ID=alumno1w1;Password=alumno1w1"

namespace TUP_PI_EF_GIMNASIO.Presentacion
{
    public partial class FrmReserva : Form
    {
        private AccesoDatos accesoDatos = new AccesoDatos();
        int i = 0;
        public FrmReserva()
        {
            InitializeComponent();
        }

        private void FrmInmuebles_Load(object sender, EventArgs e)
        {
            DataTable dataTable = accesoDatos.ConsultarTabla("Modalidades");
            cboModalidad.DataSource = dataTable;
            cboModalidad.ValueMember = dataTable.Columns[0].ColumnName;
            cboModalidad.DisplayMember = dataTable.Columns[1].ColumnName;
            cboModalidad.SelectedIndex = -1;
            txtNumero.Enabled = false;
            cboModalidad.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Carcar la opcion, revisando el nombre del rbt

            int tipoServicio = 0;

            if (rbtPrincipiante.Checked)
            {
                tipoServicio = 1;
            }
            if (rbtIntermedio.Checked)
            {
                tipoServicio = 2;
            }
            if (rbtAvanzado.Checked)
            {
                tipoServicio = 3;
            }



            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Porfavor ingrese el Cliente");
                txtCliente.Focus();

            }
            // Te obliga a marcar una opcion del combo box
            else if (cboModalidad.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor marque una opcion");
                cboModalidad.Focus();
            }
            //Te obliga a marcar un boton
            else if (!rbtPrincipiante.Checked && !rbtIntermedio.Checked && !rbtAvanzado.Checked)
            {
                MessageBox.Show("Porfavor marque su dificultad");
                
            }
            // Si hay una opcion determinada  que no pueda seleccionarse por el rbt anterior
            else if (Convert.ToInt32(cboModalidad.SelectedValue) == 4 && rbtPrincipiante.Checked)
            {
                MessageBox.Show("Usted no podra inscribirse a este tipo de competencia por ser principiante");
            }

            //Seleccionar bien la fecha, eneste caso que no sea mayor
            else if (dtpFecha.Value.Date < DateTime.Now)
            {
                MessageBox.Show("Seleccione bien la fecha");
            }
            else if (i != 1)
            {
                // Crear nuevo contrato
                string consultasql = "INSERT INTO Reservas (cliente, modalidad, nivelDificultad, fechaReserva) " +
                   " VALUES ('" + txtCliente.Text + "'," +
                   Convert.ToInt32(cboModalidad.SelectedValue) + ", '" +
                   tipoServicio + "', '" +
                   dtpFecha.Value.ToString("yyyy-MM-dd") + "')";
                int filasAfectadas = accesoDatos.ActualizarBD(consultasql);
                MessageBox.Show("Reserva creada");
                this.Close();
            }
            else
            {
                string consultasql = "UPDATE Reservas set cliente = '" + txtCliente.Text + "', modalidad = " + Convert.ToInt32(cboModalidad.SelectedValue) +
                   " , nivelDificultad = '" + tipoServicio + "' , fechaReserva = '" + dtpFecha.Value.ToString("yyyy-MM-dd") + "'" +
                   "WHERE numero in ('" + Convert.ToInt32(txtNumero.Text) + "') ";
                int filasAfectadas = accesoDatos.ActualizarBD(consultasql);
                MessageBox.Show("Actualizacion exitosa", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                i = 0;
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Seguro que desea cancelar?", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
    
}
