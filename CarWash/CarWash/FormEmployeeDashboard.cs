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
    public partial class FormEmployeeDashboard : Form
    {
        public FormEmployeeDashboard()
        {
            InitializeComponent();
        }
        public FormEmployeeDashboard(string name)
        {
            InitializeComponent();
            lblName.Text = name;
        }

        private void btnAdminHistory_Click(object sender, EventArgs e)
        {
           
        }

        private void btnEmployeeServicces_MouseHover(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEmployeeServicces_Click(object sender, EventArgs e)
        {
            
        }

        private void btnEmployeeDashboard_Click(object sender, EventArgs e)
        {
            
        }

        private void btnEmployeeLogout_Click(object sender, EventArgs e)
        {
            
        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            UserControlEmployeeDashboard ucEDashboard = new UserControlEmployeeDashboard();
            panel4.Controls.Clear();
            panel4.Controls.Add(ucEDashboard);
            ucEDashboard.Dock = DockStyle.Fill;
        }

        private void btnEmployeeHistory_Click(object sender, EventArgs e)
        {
            UserControlEmployeeHistory ucEHistory = new UserControlEmployeeHistory();
            panel4.Controls.Clear();
            panel4.Controls.Add(ucEHistory);
            ucEHistory.Dock = DockStyle.Fill;
        }

        private void btnAdminLogout_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are You Sure ?", "Attention", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (res == DialogResult.No)
                return;
            this.Hide();
            new FormLogin().Show();
        }

        private void btnEmployeeServicces_Click_1(object sender, EventArgs e)
        {
            UserControlEmployeeServices ucEServices = new UserControlEmployeeServices();
            panel4.Controls.Clear();
            panel4.Controls.Add(ucEServices);
            ucEServices.Dock = DockStyle.Fill;
        }
    }
}
