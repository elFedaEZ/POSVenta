using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSVenta
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(btnLogout_Click);
        }

        private void AbrirFormularioEnPanel(Form frm, Button botonSeleccionado)
        {
            if (pnlForm.Controls.Count > 0)
            {
                pnlForm.Controls.RemoveAt(0);
            }

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlForm.Controls.Add(frm);
            pnlForm.Tag = frm;

            lblTitulo.Text = frm.Text;

            frm.Show();
        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            if (pnlForm.Controls.Count > 0)
            {
                pnlForm.Controls.RemoveAt(0);
            }
            AbrirFormularioEnPanel(new FrmVenta(), null);
        }

        private void btnCaja_Click(object sender, EventArgs e)
        {
            if (pnlForm.Controls.Count > 0)
            {
                pnlForm.Controls.RemoveAt(0);
            }
            AbrirFormularioEnPanel(new FrmContable(), null);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            if (pnlForm.Controls.Count > 0)
            {
                pnlForm.Controls.RemoveAt(0);
            }
            AbrirFormularioEnPanel(new FrmProductos(), null);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (pnlForm.Controls.Count > 0)
            {
                pnlForm.Controls.RemoveAt(0);
            }
            AbrirFormularioEnPanel(new FrmSettings(), null);
        }
        //private void CerrarForm(object sender, FormClosingEventArgs e)
        //{
        //    // Hide the current form
        //    this.Hide();

        //    // Create an instance of the new form and show it
        //    FrmLogin frmLogin = new FrmLogin();
        //    frmLogin.Show();
        //}
    }

    
}
