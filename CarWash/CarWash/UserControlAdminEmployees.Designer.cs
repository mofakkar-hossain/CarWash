namespace CarWash
{
    partial class UserControlAdminEmployees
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAdminUserName = new System.Windows.Forms.TextBox();
            this.txtAdminUserID = new System.Windows.Forms.TextBox();
            this.txtAdminUserPass = new System.Windows.Forms.TextBox();
            this.txtAdminEmail = new System.Windows.Forms.TextBox();
            this.btnAdminSearch = new System.Windows.Forms.Label();
            this.lblAdminAdd = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblAdminDelete = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvUser = new System.Windows.Forms.DataGridView();
            this.UserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Userpass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Useremail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.role = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnShow = new System.Windows.Forms.Button();
            this.carWashDBDataSet = new CarWash.CarWashDBDataSet();
            this.userinfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.userinfoTableAdapter = new CarWash.CarWashDBDataSetTableAdapters.UserinfoTableAdapter();
            this.label6 = new System.Windows.Forms.Label();
            this.txtAdminRole = new System.Windows.Forms.TextBox();
            this.txtAdminNid = new System.Windows.Forms.TextBox();
            this.lblNid = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUser)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.carWashDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userinfoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(93, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "UserName";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(324, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(165, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "UserID";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(548, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(159, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "Password";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(97, 164);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(157, 24);
            this.label4.TabIndex = 4;
            this.label4.Text = "Email";
            // 
            // txtAdminUserName
            // 
            this.txtAdminUserName.Location = new System.Drawing.Point(97, 101);
            this.txtAdminUserName.Name = "txtAdminUserName";
            this.txtAdminUserName.Size = new System.Drawing.Size(157, 22);
            this.txtAdminUserName.TabIndex = 7;
            this.txtAdminUserName.TextChanged += new System.EventHandler(this.txtAdminUserName_TextChanged);
            // 
            // txtAdminUserID
            // 
            this.txtAdminUserID.Location = new System.Drawing.Point(328, 101);
            this.txtAdminUserID.Name = "txtAdminUserID";
            this.txtAdminUserID.Size = new System.Drawing.Size(161, 22);
            this.txtAdminUserID.TabIndex = 8;
            // 
            // txtAdminUserPass
            // 
            this.txtAdminUserPass.Location = new System.Drawing.Point(552, 101);
            this.txtAdminUserPass.Name = "txtAdminUserPass";
            this.txtAdminUserPass.Size = new System.Drawing.Size(155, 22);
            this.txtAdminUserPass.TabIndex = 9;
            // 
            // txtAdminEmail
            // 
            this.txtAdminEmail.Location = new System.Drawing.Point(97, 191);
            this.txtAdminEmail.Name = "txtAdminEmail";
            this.txtAdminEmail.Size = new System.Drawing.Size(157, 22);
            this.txtAdminEmail.TabIndex = 10;
            // 
            // btnAdminSearch
            // 
            this.btnAdminSearch.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnAdminSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminSearch.ForeColor = System.Drawing.Color.White;
            this.btnAdminSearch.Location = new System.Drawing.Point(323, 290);
            this.btnAdminSearch.Name = "btnAdminSearch";
            this.btnAdminSearch.Size = new System.Drawing.Size(157, 37);
            this.btnAdminSearch.TabIndex = 16;
            this.btnAdminSearch.Text = "Search";
            this.btnAdminSearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAdminSearch.Click += new System.EventHandler(this.label10_Click);
            // 
            // lblAdminAdd
            // 
            this.lblAdminAdd.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lblAdminAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminAdd.ForeColor = System.Drawing.Color.White;
            this.lblAdminAdd.Location = new System.Drawing.Point(92, 354);
            this.lblAdminAdd.Name = "lblAdminAdd";
            this.lblAdminAdd.Size = new System.Drawing.Size(157, 37);
            this.lblAdminAdd.TabIndex = 17;
            this.lblAdminAdd.Text = "Add";
            this.lblAdminAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAdminAdd.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(323, 354);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(157, 37);
            this.label8.TabIndex = 18;
            this.label8.Text = "Edit";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // lblAdminDelete
            // 
            this.lblAdminDelete.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lblAdminDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminDelete.ForeColor = System.Drawing.Color.White;
            this.lblAdminDelete.Location = new System.Drawing.Point(547, 354);
            this.lblAdminDelete.Name = "lblAdminDelete";
            this.lblAdminDelete.Size = new System.Drawing.Size(157, 37);
            this.lblAdminDelete.TabIndex = 19;
            this.lblAdminDelete.Text = "Delete";
            this.lblAdminDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAdminDelete.Click += new System.EventHandler(this.label9_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvUser);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 445);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(779, 245);
            this.panel1.TabIndex = 20;
            // 
            // dgvUser
            // 
            this.dgvUser.AllowUserToAddRows = false;
            this.dgvUser.AllowUserToDeleteRows = false;
            this.dgvUser.BackgroundColor = System.Drawing.Color.White;
            this.dgvUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUser.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.UserID,
            this.Username,
            this.Userpass,
            this.Useremail,
            this.nid,
            this.role});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.CornflowerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUser.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUser.Location = new System.Drawing.Point(0, 0);
            this.dgvUser.Name = "dgvUser";
            this.dgvUser.ReadOnly = true;
            this.dgvUser.RowHeadersWidth = 51;
            this.dgvUser.RowTemplate.Height = 24;
            this.dgvUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUser.Size = new System.Drawing.Size(779, 245);
            this.dgvUser.TabIndex = 0;
            this.dgvUser.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUser_CellContentClick);
            this.dgvUser.DoubleClick += new System.EventHandler(this.dgvUser_DoubleClick);
            // 
            // UserID
            // 
            this.UserID.DataPropertyName = "UserID";
            this.UserID.HeaderText = "UserID";
            this.UserID.MinimumWidth = 6;
            this.UserID.Name = "UserID";
            this.UserID.ReadOnly = true;
            this.UserID.Width = 125;
            // 
            // Username
            // 
            this.Username.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Username.DataPropertyName = "UserName";
            this.Username.HeaderText = "Name";
            this.Username.MinimumWidth = 6;
            this.Username.Name = "Username";
            this.Username.ReadOnly = true;
            // 
            // Userpass
            // 
            this.Userpass.DataPropertyName = "UserPass";
            this.Userpass.HeaderText = "Password";
            this.Userpass.MinimumWidth = 6;
            this.Userpass.Name = "Userpass";
            this.Userpass.ReadOnly = true;
            this.Userpass.Width = 125;
            // 
            // Useremail
            // 
            this.Useremail.DataPropertyName = "UserEmail";
            this.Useremail.HeaderText = "Email";
            this.Useremail.MinimumWidth = 6;
            this.Useremail.Name = "Useremail";
            this.Useremail.ReadOnly = true;
            this.Useremail.Width = 125;
            // 
            // nid
            // 
            this.nid.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.nid.DataPropertyName = "UserNid";
            this.nid.HeaderText = "NidNo.";
            this.nid.MinimumWidth = 6;
            this.nid.Name = "nid";
            this.nid.ReadOnly = true;
            // 
            // role
            // 
            this.role.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.role.DataPropertyName = "UserRole";
            this.role.HeaderText = "Role";
            this.role.MinimumWidth = 6;
            this.role.Name = "role";
            this.role.ReadOnly = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnShow);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 419);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(779, 26);
            this.panel2.TabIndex = 21;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(650, 0);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(129, 25);
            this.btnShow.TabIndex = 0;
            this.btnShow.Text = "<< Show Details";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // carWashDBDataSet
            // 
            this.carWashDBDataSet.DataSetName = "CarWashDBDataSet";
            this.carWashDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // userinfoBindingSource
            // 
            this.userinfoBindingSource.DataMember = "Userinfo";
            this.userinfoBindingSource.DataSource = this.carWashDBDataSet;
            // 
            // userinfoTableAdapter
            // 
            this.userinfoTableAdapter.ClearBeforeFill = true;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(552, 164);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 24);
            this.label6.TabIndex = 6;
            this.label6.Text = "Role";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtAdminRole
            // 
            this.txtAdminRole.Location = new System.Drawing.Point(552, 191);
            this.txtAdminRole.Name = "txtAdminRole";
            this.txtAdminRole.Size = new System.Drawing.Size(155, 22);
            this.txtAdminRole.TabIndex = 12;
            // 
            // txtAdminNid
            // 
            this.txtAdminNid.Location = new System.Drawing.Point(328, 191);
            this.txtAdminNid.Name = "txtAdminNid";
            this.txtAdminNid.Size = new System.Drawing.Size(161, 22);
            this.txtAdminNid.TabIndex = 11;
            // 
            // lblNid
            // 
            this.lblNid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNid.Location = new System.Drawing.Point(328, 164);
            this.lblNid.Name = "lblNid";
            this.lblNid.Size = new System.Drawing.Size(161, 24);
            this.lblNid.TabIndex = 5;
            this.lblNid.Text = "NID No";
            this.lblNid.Click += new System.EventHandler(this.label5_Click);
            // 
            // UserControlAdminEmployees
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblAdminDelete);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblAdminAdd);
            this.Controls.Add(this.btnAdminSearch);
            this.Controls.Add(this.txtAdminRole);
            this.Controls.Add(this.txtAdminNid);
            this.Controls.Add(this.txtAdminEmail);
            this.Controls.Add(this.txtAdminUserPass);
            this.Controls.Add(this.txtAdminUserID);
            this.Controls.Add(this.txtAdminUserName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblNid);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Location = new System.Drawing.Point(200, 0);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UserControlAdminEmployees";
            this.Size = new System.Drawing.Size(779, 690);
            this.Load += new System.EventHandler(this.UserControlAdminEmployees_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUser)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.carWashDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userinfoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAdminUserName;
        private System.Windows.Forms.TextBox txtAdminUserID;
        private System.Windows.Forms.TextBox txtAdminUserPass;
        private System.Windows.Forms.TextBox txtAdminEmail;
        private System.Windows.Forms.Label btnAdminSearch;
        private System.Windows.Forms.Label lblAdminAdd;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblAdminDelete;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.BindingSource userinfoBindingSource;
        private CarWashDBDataSet carWashDBDataSet;
        private CarWashDBDataSetTableAdapters.UserinfoTableAdapter userinfoTableAdapter;
        private System.Windows.Forms.DataGridView dgvUser;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAdminRole;
        private System.Windows.Forms.TextBox txtAdminNid;
        private System.Windows.Forms.Label lblNid;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn Userpass;
        private System.Windows.Forms.DataGridViewTextBoxColumn Useremail;
        private System.Windows.Forms.DataGridViewTextBoxColumn nid;
        private System.Windows.Forms.DataGridViewTextBoxColumn role;
    }
}
