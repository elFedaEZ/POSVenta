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
    public partial class FrmProductos : Form
    {
        string connectionString = "Data Source=DESKTOP-L7RB6AA\\SQLEXPRESS; Initial Catalog=DB_pos; Integrated Security=True";
        public FrmProductos()
        {
            InitializeComponent();
            CargarInventario();
            ConfigurarGrilla();
        }

        private void CargarInventario()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    // Seleccionamos las columnas que quieres mostrar. 
                    // Si quieres mostrar TODO, puedes usar "SELECT * FROM productos"
                    string query = "SELECT IDprod as 'Código de Barras', nombreProd as 'Descripción', cantProd as 'Cantidad Unitaria', precioCosto as 'Costo' FROM productos";

                    // El DataAdapter es el intermediario que "transporta" los datos
                    SqlDataAdapter adaptador = new SqlDataAdapter(query, con);

                    // El DataTable es una tabla en memoria (RAM)
                    DataTable dt = new DataTable();

                    // Llenamos la tabla en memoria con los datos de SQL
                    adaptador.Fill(dt);

                    // Asignamos esa tabla como la fuente de datos de tu DataGridView
                    dgvStock.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar el stock: " + ex.Message);
                }
            }
        }



        private void LimpiarCampos()
        {
            txtCod.Clear();
            txtNombre.Clear();
            txtCant.Clear();
            txtCosto.Clear();
            txtCod.Focus();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // A. VALIDACIONES BASICAS
            if (string.IsNullOrEmpty(txtCod.Text) || string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtCosto.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos.");
                return;
            }

            // Validar que el costo sea un número
            decimal costo;
            if (!decimal.TryParse(txtCosto.Text, out costo))
            {
                MessageBox.Show("El costo debe ser un valor numérico válido.");
                return;
            }

            // Validar que la cantidad sea un número
            decimal cant;
            if (!decimal.TryParse(txtCant.Text, out cant))
            {
                MessageBox.Show("La cantidad debe ser un valor numérico válido.");
                return;
            }

            // B. INSERTAR EN SQL SERVER
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Query de inserción
                string query = "INSERT INTO productos (IDprod, nombreProd, cantProd, precioCosto) VALUES (@id, @nombre, @cant, @costo)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", txtCod.Text.Trim());
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@cant", cant);
                cmd.Parameters.AddWithValue("@costo", costo);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery(); // Ejecuta la inserción

                    MessageBox.Show("Producto agregado correctamente.");

                    // C. LIMPIEZA Y REFRESCO
                    LimpiarCampos();
                    CargarInventario(); // Recargamos la grilla para ver el cambio
                }
                catch (SqlException ex)
                {
                    // El error 2627 es "Violación de llave primaria" (Código repetido)
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("Error: Ya existe un producto con ese Código.");
                    }
                    else
                    {
                        MessageBox.Show("Error SQL: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnAgregarP_Click(object sender, EventArgs e)
        {
            if (pnlAgregarP.Visible == true)
            {
                pnlAgregarP.Visible = false;
            }
            else
            {
                pnlAgregarP.Visible = true;
            }
        }

        private void ConfigurarGrilla()
        {
            dgvStock.Columns["Costo"].DefaultCellStyle.Format = "C0";
        }
    }
}
