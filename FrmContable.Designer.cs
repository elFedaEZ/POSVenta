namespace POSVenta
{
    partial class FrmContable
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvRegCompra = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblEstadoCaja = new System.Windows.Forms.Label();
            this.btnCajaAC = new System.Windows.Forms.Button();
            this.btnRegistro = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegCompra)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRegCompra
            // 
            this.dgvRegCompra.AllowUserToAddRows = false;
            this.dgvRegCompra.AllowUserToDeleteRows = false;
            this.dgvRegCompra.AllowUserToResizeColumns = false;
            this.dgvRegCompra.AllowUserToResizeRows = false;
            this.dgvRegCompra.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRegCompra.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRegCompra.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvRegCompra.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRegCompra.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(168)))), ((int)(((byte)(199)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRegCompra.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRegCompra.ColumnHeadersHeight = 30;
            this.dgvRegCompra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRegCompra.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRegCompra.EnableHeadersVisualStyles = false;
            this.dgvRegCompra.Location = new System.Drawing.Point(12, 42);
            this.dgvRegCompra.Name = "dgvRegCompra";
            this.dgvRegCompra.RowHeadersVisible = false;
            this.dgvRegCompra.Size = new System.Drawing.Size(776, 265);
            this.dgvRegCompra.TabIndex = 0;
            this.dgvRegCompra.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRegCompra_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(579, 385);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "Estado de Caja:";
            // 
            // lblEstadoCaja
            // 
            this.lblEstadoCaja.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstadoCaja.AutoSize = true;
            this.lblEstadoCaja.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoCaja.Location = new System.Drawing.Point(705, 385);
            this.lblEstadoCaja.Name = "lblEstadoCaja";
            this.lblEstadoCaja.Size = new System.Drawing.Size(16, 19);
            this.lblEstadoCaja.TabIndex = 2;
            this.lblEstadoCaja.Text = "-";
            // 
            // btnCajaAC
            // 
            this.btnCajaAC.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCajaAC.Location = new System.Drawing.Point(583, 418);
            this.btnCajaAC.Name = "btnCajaAC";
            this.btnCajaAC.Size = new System.Drawing.Size(205, 37);
            this.btnCajaAC.TabIndex = 3;
            this.btnCajaAC.Text = "Abrir/Cerrar Caja";
            this.btnCajaAC.UseVisualStyleBackColor = true;
            // 
            // btnRegistro
            // 
            this.btnRegistro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistro.Location = new System.Drawing.Point(675, 323);
            this.btnRegistro.Name = "btnRegistro";
            this.btnRegistro.Size = new System.Drawing.Size(113, 37);
            this.btnRegistro.TabIndex = 4;
            this.btnRegistro.Text = "Ver Registro";
            this.btnRegistro.UseVisualStyleBackColor = true;
            this.btnRegistro.Click += new System.EventHandler(this.btnRegistro_Click);
            // 
            // FrmContable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 516);
            this.Controls.Add(this.btnRegistro);
            this.Controls.Add(this.btnCajaAC);
            this.Controls.Add(this.lblEstadoCaja);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvRegCompra);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(816, 555);
            this.Name = "FrmContable";
            this.Text = "CAJA";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegCompra)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvRegCompra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblEstadoCaja;
        private System.Windows.Forms.Button btnCajaAC;
        private System.Windows.Forms.Button btnRegistro;
    }
}