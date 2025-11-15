namespace CarWash
{
    partial class UserControlEmployeeHistory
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvEBilling = new System.Windows.Forms.DataGridView();
            this.BillingID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ServiceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BillingTotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblBillingID = new System.Windows.Forms.Label();
            this.btnSerch = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEBilling)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvEBilling
            // 
            this.dgvEBilling.AllowUserToAddRows = false;
            this.dgvEBilling.AllowUserToDeleteRows = false;
            this.dgvEBilling.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEBilling.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.BillingID,
            this.ServiceID,
            this.BillingTotalAmount});
            this.dgvEBilling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEBilling.Location = new System.Drawing.Point(0, 0);
            this.dgvEBilling.Name = "dgvEBilling";
            this.dgvEBilling.ReadOnly = true;
            this.dgvEBilling.RowHeadersWidth = 51;
            this.dgvEBilling.RowTemplate.Height = 24;
            this.dgvEBilling.Size = new System.Drawing.Size(779, 470);
            this.dgvEBilling.TabIndex = 0;
            // 
            // BillingID
            // 
            this.BillingID.DataPropertyName = "BillingID";
            this.BillingID.HeaderText = "BilllingID";
            this.BillingID.MinimumWidth = 6;
            this.BillingID.Name = "BillingID";
            this.BillingID.ReadOnly = true;
            this.BillingID.Width = 200;
            // 
            // ServiceID
            // 
            this.ServiceID.DataPropertyName = "ServiceID";
            this.ServiceID.HeaderText = "ServiceID";
            this.ServiceID.MinimumWidth = 6;
            this.ServiceID.Name = "ServiceID";
            this.ServiceID.ReadOnly = true;
            this.ServiceID.Width = 200;
            // 
            // BillingTotalAmount
            // 
            this.BillingTotalAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.BillingTotalAmount.DataPropertyName = "BillingTotalAmount";
            this.BillingTotalAmount.HeaderText = "BillingTotalAmount";
            this.BillingTotalAmount.MinimumWidth = 6;
            this.BillingTotalAmount.Name = "BillingTotalAmount";
            this.BillingTotalAmount.ReadOnly = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblBillingID);
            this.panel1.Controls.Add(this.btnSerch);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(779, 690);
            this.panel1.TabIndex = 1;
            // 
            // lblBillingID
            // 
            this.lblBillingID.Location = new System.Drawing.Point(0, 90);
            this.lblBillingID.Name = "lblBillingID";
            this.lblBillingID.Size = new System.Drawing.Size(132, 41);
            this.lblBillingID.TabIndex = 3;
            this.lblBillingID.Text = "BillingID";
            this.lblBillingID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSerch
            // 
            this.btnSerch.Location = new System.Drawing.Point(386, 125);
            this.btnSerch.Name = "btnSerch";
            this.btnSerch.Size = new System.Drawing.Size(89, 40);
            this.btnSerch.TabIndex = 2;
            this.btnSerch.Text = "Search";
            this.btnSerch.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(3, 134);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(324, 22);
            this.textBox1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvEBilling);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 220);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(779, 470);
            this.panel2.TabIndex = 0;
            // 
            // UserControlEmployeeHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Location = new System.Drawing.Point(200, 0);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UserControlEmployeeHistory";
            this.Size = new System.Drawing.Size(779, 690);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEBilling)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEBilling;
        private System.Windows.Forms.DataGridViewTextBoxColumn BillingID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ServiceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn BillingTotalAmount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblBillingID;
        private System.Windows.Forms.Button btnSerch;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panel2;
    }
}
