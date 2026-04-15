using System;
using Microsoft.VisualBasic;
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
    public partial class FrmVenta : Form
    {
        string connectionString = "Data Source=DESKTOP-L7RB6AA\\SQLEXPRESS; Initial Catalog=DB_pos; Integrated Security=True";
        public FrmVenta()
        {
            InitializeComponent();
            ConfigurarGrilla();
            txtCodigo.Select();
        }


        private void ConfigurarGrilla()
        {
            // Limpiamos por si acaso
            dgvDetalle.Columns.Clear();

            // Agregamos las columnas: nombre interno, texto de cabecera
            dgvDetalle.Columns.Add("ColCodigo", "Código");
            dgvDetalle.Columns.Add("ColNombre", "Producto");
            dgvDetalle.Columns.Add("ColPrecio", "Precio");
            dgvDetalle.Columns.Add("ColCantidad", "Cantidad");
            dgvDetalle.Columns.Add("ColSubtotal", "Subtotal");

            // Opcional: Formato de moneda para precio y subtotal
            dgvDetalle.Columns["ColPrecio"].DefaultCellStyle.Format = "C0";
            dgvDetalle.Columns["ColSubtotal"].DefaultCellStyle.Format = "C0";
        }

        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Evita el sonido "ding" de Windows

                string IDprod = txtCodigo.Text.Trim();

                if (!string.IsNullOrEmpty(IDprod))
                {
                    AgregarProducto(IDprod);
                }

                // Limpiamos el textbox y mantenemos el foco para el siguiente producto
                txtCodigo.Clear();
                txtCodigo.Focus();
            }
        }

        private void AgregarProducto(string IDprod)
        {
            // 1. Primero verificamos si el producto YA existe en la grilla
            bool existeEnGrilla = false;

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                // Importante: Usar el nombre de la columna o el índice
                if (row.Cells["ColCodigo"].Value != null &&
                    row.Cells["ColCodigo"].Value.ToString() == IDprod)
                {
                    // Si existe, aumentamos la cantidad
                    int cantidadActual = Convert.ToInt32(row.Cells["ColCantidad"].Value);
                    decimal precio = Convert.ToDecimal(row.Cells["ColPrecio"].Value);

                    cantidadActual++; // Sumamos 1

                    row.Cells["ColCantidad"].Value = cantidadActual;
                    row.Cells["ColSubtotal"].Value = cantidadActual * precio;

                    existeEnGrilla = true;
                    break; // Salimos del bucle porque ya lo encontramos
                }
            }

            // 2. Si NO existe en la grilla, lo buscamos en la base de datos
            if (!existeEnGrilla)
            {
                BuscarYAgregarDesdeBD(IDprod);
            }

            // 3. Actualizamos el Total General
            CalcularTotalVenta();
        }

        private void BuscarYAgregarDesdeBD(string codigo)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // 1. Consulta actualizada con tus nombres de tabla y columnas
                string query = "SELECT nombreProd, precioCosto FROM productos WHERE IDprod = @Codigo";

                SqlCommand cmd = new SqlCommand(query, con);
                // Asumiendo que IDprod es de tipo texto/varchar en la BD. 
                // Si IDprod es numérico (int) y tu textbox envía texto, podrías necesitar convertirlo:
                // cmd.Parameters.AddWithValue("@Codigo", int.Parse(codigo));
                cmd.Parameters.AddWithValue("@Codigo", codigo);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // 2. Lectura actualizada usando las nuevas columnas
                        string nombre = reader["nombreProd"].ToString();

                        // Asegúrate de que precioCosto en SQL no sea NULL, o usa lógica para manejarlo
                        decimal precio = Convert.ToDecimal(reader["precioCosto"]);

                        int cantidad = 1;
                        decimal subtotal = precio * cantidad;

                        // Agregamos la fila al DataGridView
                        // Nota: El primer valor es 'codigo', que viene del TextBox, no de la BD en este caso
                        dgvDetalle.Rows.Add(codigo, nombre, precio, cantidad, subtotal);
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar: " + ex.Message);
                }
            }
        }

        private void CalcularTotalVenta()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.Cells["ColSubtotal"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["ColSubtotal"].Value);
                }
            }

            lblSubT.Text = $"${total}";
            lblTotal.Text = $"${total}"; // Formato de moneda
        }


        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Que haya productos
            if (dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en la lista para vender.");
                return;
            }

            if (string.IsNullOrEmpty(cbPago.Text))
            {
                MessageBox.Show("Por favor, selecciona un Método de Pago.");
                cbPago.Focus(); // Llevamos al usuario al combobox
                return;
            }

            // --- INICIO DEL PROCESO DE GUARDADO ---

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // ---------------------------------------------------------
                    // PASO A: Guardar Cabecera (Fecha y MetPago)
                    // ---------------------------------------------------------

                    // Actualizamos la query para incluir la columna MetPago
                    string queryCabecera = "INSERT INTO RegistroCompra (FechaCompra, MetPago) VALUES (@fecha, @pago); SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdCabecera = new SqlCommand(queryCabecera, con, transaction);
                    cmdCabecera.Parameters.AddWithValue("@fecha", DateTime.Now);

                    // Aquí agregamos el valor seleccionado en el ComboBox
                    cmdCabecera.Parameters.AddWithValue("@pago", cbPago.Text);

                    // Obtenemos el ID generado automáticamente
                    int idCompraGenerado = Convert.ToInt32(cmdCabecera.ExecuteScalar());

                    // ---------------------------------------------------------
                    // PASO B: Guardar Detalle (Productos de la grilla)
                    // ---------------------------------------------------------
                    foreach (DataGridViewRow row in dgvDetalle.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string queryDetalle = "INSERT INTO DetalleVenta (IDCompra, IDprod, Cantidad, Subtotal) VALUES (@idCompra, @idProd, @cant, @subtotal)";

                            SqlCommand cmdDetalle = new SqlCommand(queryDetalle, con, transaction);

                            cmdDetalle.Parameters.AddWithValue("@idCompra", idCompraGenerado);
                            cmdDetalle.Parameters.AddWithValue("@idProd", row.Cells["ColCodigo"].Value.ToString());
                            cmdDetalle.Parameters.AddWithValue("@cant", Convert.ToInt32(row.Cells["ColCantidad"].Value));
                            cmdDetalle.Parameters.AddWithValue("@subtotal", Convert.ToDecimal(row.Cells["ColSubtotal"].Value));

                            cmdDetalle.ExecuteNonQuery();
                        }
                    }

                    // ---------------------------------------------------------
                    // PASO C: Confirmar Transacción
                    // ---------------------------------------------------------
                    transaction.Commit();

                    MessageBox.Show($"Venta #{idCompraGenerado} registrada con éxito.\nMétodo de Pago: {cbPago.Text}");

                    // Limpieza final
                    dgvDetalle.Rows.Clear();
                    lblTotal.Text = "-";
                    cbPago.SelectedIndex = -1; // Reiniciamos el combo de pago
                    lblDescuento.Text = "No"; // Limpiamos el label de descuento si existía
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Ocurrió un error y se canceló la venta: " + ex.Message);
                }
            }

            //else
            //{
            //    dgvDetalle.Rows.Clear();
            //    lblSubT.Text = "-";
            //    lblTotal.Text = "-";
            //    lblDescuento.Text = "No";
            //    cbPago.Text = "";
            //    MessageBox.Show("Cobro realizado con éxito.");
            //    txtCodigo.Select();
            //}  
        }

        private void cbPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPago.Text == "Debito")
            {
                lblDescuento.Text = "10%";
            }
            else
            {
                lblDescuento.Text = "No";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmProductos frmProductos = new FrmProductos();
            frmProductos.ShowDialog();
        }

        private void btnFCaja_Click(object sender, EventArgs e)
        {
            FrmContable frmContable = new FrmContable();
            frmContable.Show();
        }

        private void btnEditCant_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.Rows.Count == 0) 
            {
                MessageBox.Show("No hay productos para editar.");
                return;
            }

            int indiceUltimaFila = dgvDetalle.Rows.Count - 1;

            DataGridViewRow fila = dgvDetalle.Rows[indiceUltimaFila];

            string nombreProd = fila.Cells["ColNombre"].Value.ToString();
            string cantActual = fila.Cells["ColCantidad"].Value.ToString();
            string nuevaCantidadStr = Interaction.InputBox($"Ingrese cantidad para: {nombreProd}", "Editar Cantidad", cantActual);
            if(!string.IsNullOrEmpty(nuevaCantidadStr) && int.TryParse(nuevaCantidadStr, out int nuevaCant)) 
            {
                if (nuevaCant > 0)
                {
                    fila.Cells["ColCantidad"].Value = nuevaCant;

                    decimal precio = Convert.ToDecimal(fila.Cells["ColPrecio"].Value);
                    fila.Cells["ColSubtotal"].Value = precio * nuevaCant;

                    CalcularTotalVenta();
                }
                else
                {
                    MessageBox.Show("La cantidad debe ser mayor a 0");
                }
            }
        
        }

        private void FrmVenta_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                btnEditCant.PerformClick();
            }
        }
    }
}
