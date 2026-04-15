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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(btnExit_Click);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmMenu frmMenu = new FrmMenu();
            frmMenu.ShowDialog();
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //private void CerrarForm(object sender, FormClosingEventArgs e)
        //{
        //    // Close app
        //    Application.Exit();

        //    // Prevent the current form from actually closing right away
        //    //e.Cancel = true;

        //    // Hide the current form
        //    //this.Hide();

        //    // Create an instance of the new form and show it
        //    //FrmLogin frmLogin = new FrmLogin();
        //    //frmLogin.Show();

        //}
    }
}
