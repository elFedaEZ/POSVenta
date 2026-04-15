using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace POSVenta
{
    public partial class FrmContable : Form
    {
        string connectionString = "Data Source=DESKTOP-L7RB6AA\\SQLEXPRESS; Initial Catalog=DB_pos; Integrated Security=True";
        public FrmContable()
        {
            InitializeComponent();
            CargarTabla();
        }

        private void CargarTabla()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            try
            {
                string query = "SELECT IDCompra AS 'Codigo de Compra', FechaCompra AS 'Fecha de compra' FROM RegistroCompra WHERE FechaCompra LIKE GETDATE()";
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
            // 1. Validar que el click no fue en el encabezado (la fila -1)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRegCompra.Rows[e.RowIndex];

                // 2. SOLUCIÓN AL ERROR: Usamos el índice [0] en lugar del nombre "IDCompra".
                // [0] significa "La primera columna a la izquierda".
                // Si tu ID está en la segunda columna, cambia el 0 por un 1.
                if (row.Cells[0].Value != null)
                {
                    // Convertimos el valor de esa celda a número entero
                    int idSeleccionado = Convert.ToInt32(row.Cells[0].Value);

                    // 3. Abrimos el formulario de detalle enviando el ID capturado
                    FrmDetCompra formDetalle = new FrmDetCompra(idSeleccionado);
                    formDetalle.ShowDialog();
                }
            }
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            FrmContableHist frmContableHist = new FrmContableHist();
            frmContableHist.ShowDialog();
        }
    }
}
