using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFADBG;

namespace CarWash
{
    public partial class FormLogin : Form
    {

        private DataAccess Da { get; set; }
        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        public bool IsValidToLogin()
        {
            if(string.IsNullOrEmpty(this.txtUserID.Text) || string.IsNullOrEmpty(this.txtPassword.Text))
                return false;
            else
                return true;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblUserID_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblLogin_Click(object sender, EventArgs e)
        {

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        string name;
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string sql = "select * from Userinfo where UserID = '" + this.txtUserID.Text + "' and UserPass = '" + this.txtPassword.Text + "';";
            DataSet ds = this.Da.ExecuteQuery(sql);
            
            if(IsValidToLogin())
            {
                if (ds.Tables[0].Rows.Count == 1)
                {
                    name = ds.Tables[0].Rows[0][2].ToString();
                    var role = ds.Tables[0].Rows[0][4].ToString();
                    if (role == "manager")
                    {
                        this.Hide();
                        new FormAdminDashboard(name).Show();
                    }
                    else if (role == "employee")
                    {
                        this.Hide();
                        new FormEmployeeDashboard(name).Show();
                    }

                }
                else
                {
                    MessageBox.Show("Invalid User");
                }
            } 
            else
            {
                MessageBox.Show("Fill all The Box");
            }
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {


        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }
    }
}
