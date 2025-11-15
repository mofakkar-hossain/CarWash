using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarWash
{
    public partial class FormAdminDashboard : Form
    {
       

        public FormAdminDashboard()
        {
            InitializeComponent();
        }
        public FormAdminDashboard(string name)
        {
            InitializeComponent();
            lblEName.Text = name;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            try
            {
                UserControlAdminDashboard ucADashboard = new UserControlAdminDashboard();
                panel4.Controls.Clear();
                panel4.Controls.Add(ucADashboard);
                ucADashboard.Dock = DockStyle.Fill;
            }
            catch(Exception exc) 
            {
                MessageBox.Show("Error\n" + exc);
            }
        }

        private void btnAdminServices_Click(object sender, EventArgs e)
        {
            try
            {
                UserControlAdminServices ucAServices = new UserControlAdminServices();
                panel4.Controls.Clear();
                panel4.Controls.Add(ucAServices);
                ucAServices.Dock = DockStyle.Fill;
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error\n" + exc);
            }
           
        }

        private void btnAdminEmployees_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAdminHistory_Click(object sender, EventArgs e)
        {
            try
            {
                UserControlAdminHistory ucAHistory = new UserControlAdminHistory();
                panel4.Controls.Clear();
                panel4.Controls.Add(ucAHistory);
                ucAHistory.Dock = DockStyle.Fill;
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error\n" + exc);
            }
            
        }

        private void btnAdminLogout_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are you sure ?", "Attention", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (res == DialogResult.No)
                return;
            this.Hide();
            new FormLogin().Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                UserControlAdminEmployees ucAEmployees = new UserControlAdminEmployees();
                panel4.Controls.Clear();
                panel4.Controls.Add(ucAEmployees);
                ucAEmployees.Dock = DockStyle.Fill;
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Occured\n" + exc);
            }

        }

        private void FormAdminDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
