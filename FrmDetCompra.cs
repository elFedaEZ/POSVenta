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
    public partial class FrmDetCompra : Form
    {
        string connectionString = "Data Source=DESKTOP-L7RB6AA\\SQLEXPRESS;Initial Catalog=DB_pos;Integrated Security=True";

        // Variable para guardar el ID que recibimos
        private int _idCompra;
        public FrmDetCompra(int idCompraRecibido)
        {
            InitializeComponent();
            _idCompra = idCompraRecibido;
        }

        private void CargarDetalles()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // AQUÍ ESTÁ LA MAGIA: USAMOS INNER JOIN
                // Necesitamos unir la tabla 'DetalleVenta' con 'Productos'
                // para mostrar el Nombre del producto y no solo su código.
                string query = @"
                    SELECT 
                        P.IDprod AS 'Código',
                        P.nombreProd AS 'Producto',
                        D.Cantidad,
                        D.Subtotal
                    FROM DetalleVenta D
                    INNER JOIN Productos P ON D.IDprod = P.IDprod
                    WHERE D.IDCompra = @id";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@id", _idCompra);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDetCompra.DataSource = dt;

                // Formato de moneda para el subtotal
                if (dgvDetCompra.Columns["Subtotal"] != null)
                    dgvDetCompra.Columns["Subtotal"].DefaultCellStyle.Format = "C0";

                decimal totalCalculado = 0;

                // Recorremos las filas de la tabla (DataTable) que acabamos de traer
                foreach (DataRow fila in dt.Rows)
                {
                    // Sumamos el valor de la columna 'Subtotal'
                    // Usamos Convert.ToDecimal para asegurar que sea un número
                    totalCalculado += Convert.ToDecimal(fila["Subtotal"]);
                }

                // Mostramos el resultado en el label con formato de moneda (C2)
                lblTotal.Text = $"{totalCalculado:C0}";
            }
        }

        private void FrmDetCompra_Load_1(object sender, EventArgs e)
        {
            
            lblCodCom.Text = "Código de compra: " + _idCompra;
            CargarDetalles();
            this.Text = lblCodCom.Text;
        }
    }
}
