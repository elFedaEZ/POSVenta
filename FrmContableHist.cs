using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSVenta
{
    public partial class FrmContableHist : Form
    {

        string connectionString = "Data Source=DESKTOP-L7RB6AA\\SQLEXPRESS; Initial Catalog=DB_pos; Integrated Security=True";
        public FrmContableHist()
        {
            InitializeComponent();
            CargarTabla();
        }

        private void CargarTabla()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
                try
                {
                    string query = "SELECT IDCompra AS 'Codigo de Compra', FechaCompra AS 'Fecha de compra' FROM RegistroCompra";
                    SqlDataAdapter adaptador = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);
                    dgvRegCompra.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar las ventas: " + ex.Message);
                }

        }


        private void dgvRegCompra_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
