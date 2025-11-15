namespace CarWash
{
    partial class FormEmployeeDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEmployeeDashboard));
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAdminLogout = new System.Windows.Forms.Button();
            this.btnEmployeeHistory = new System.Windows.Forms.Button();
            this.btnEmployeeServicces = new System.Windows.Forms.Button();
            this.btnEmployeeDashboard = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel4
            // 
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(267, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(778, 690);
            this.panel4.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1045, 690);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.panel2.Controls.Add(this.lblName);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.btnAdminLogout);
            this.panel2.Controls.Add(this.btnEmployeeHistory);
            this.panel2.Controls.Add(this.btnEmployeeServicces);
            this.panel2.Controls.Add(this.btnEmployeeDashboard);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(267, 690);
            this.panel2.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblName.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(0, 114);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(267, 38);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "Mahim";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(267, 114);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // btnAdminLogout
            // 
            this.btnAdminLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnAdminLogout.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnAdminLogout.Location = new System.Drawing.Point(0, 634);
            this.btnAdminLogout.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdminLogout.Name = "btnAdminLogout";
            this.btnAdminLogout.Size = new System.Drawing.Size(267, 53);
            this.btnAdminLogout.TabIndex = 5;
            this.btnAdminLogout.Text = "Logout";
            this.btnAdminLogout.UseVisualStyleBackColor = false;
            this.btnAdminLogout.Click += new System.EventHandler(this.btnAdminLogout_Click);
            // 
            // btnEmployeeHistory
            // 
            this.btnEmployeeHistory.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEmployeeHistory.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnEmployeeHistory.Location = new System.Drawing.Point(0, 345);
            this.btnEmployeeHistory.Margin = new System.Windows.Forms.Padding(4);
            this.btnEmployeeHistory.Name = "btnEmployeeHistory";
            this.btnEmployeeHistory.Size = new System.Drawing.Size(267, 53);
            this.btnEmployeeHistory.TabIndex = 4;
            this.btnEmployeeHistory.Text = "History";
            this.btnEmployeeHistory.UseVisualStyleBackColor = false;
            this.btnEmployeeHistory.Click += new System.EventHandler(this.btnEmployeeHistory_Click);
            // 
            // btnEmployeeServicces
            // 
            this.btnEmployeeServicces.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEmployeeServicces.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnEmployeeServicces.Location = new System.Drawing.Point(0, 284);
            this.btnEmployeeServicces.Margin = new System.Windows.Forms.Padding(4);
            this.btnEmployeeServicces.Name = "btnEmployeeServicces";
            this.btnEmployeeServicces.Size = new System.Drawing.Size(267, 53);
            this.btnEmployeeServicces.TabIndex = 2;
            this.btnEmployeeServicces.Text = "Services";
            this.btnEmployeeServicces.UseVisualStyleBackColor = false;
            this.btnEmployeeServicces.Click += new System.EventHandler(this.btnEmployeeServicces_Click_1);
            // 
            // btnEmployeeDashboard
            // 
            this.btnEmployeeDashboard.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEmployeeDashboard.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmployeeDashboard.Location = new System.Drawing.Point(0, 223);
            this.btnEmployeeDashboard.Margin = new System.Windows.Forms.Padding(4);
            this.btnEmployeeDashboard.Name = "btnEmployeeDashboard";
            this.btnEmployeeDashboard.Size = new System.Drawing.Size(267, 53);
            this.btnEmployeeDashboard.TabIndex = 1;
            this.btnEmployeeDashboard.Text = "Dashboard";
            this.btnEmployeeDashboard.UseVisualStyleBackColor = false;
            this.btnEmployeeDashboard.Click += new System.EventHandler(this.btnAdminDashboard_Click);
            // 
            // FormEmployeeDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1045, 690);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormEmployeeDashboard";
            this.Text = "EmployeeDashboard";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnAdminLogout;
        private System.Windows.Forms.Button btnEmployeeHistory;
        private System.Windows.Forms.Button btnEmployeeServicces;
        private System.Windows.Forms.Button btnEmployeeDashboard;
    }
}