using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFADBG;

namespace CarWash
{
    public partial class UserControlAdminHistory : UserControl
    {
        private DataAccess da;

        private DataAccess Da { get; set; }
        public UserControlAdminHistory()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            try
            {
                this.populateGridView();
            }

            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
        }
        public void populateGridView(string sql = "select * from Billinginfo ;")
        {
            try
            {
                DataSet ds = this.Da.ExecuteQuery(sql);

                this.dgvBilling.AutoGenerateColumns = false;
                this.dgvBilling.DataSource = ds.Tables[0];
            }

            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
