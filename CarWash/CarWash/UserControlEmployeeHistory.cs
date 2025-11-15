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
    public partial class UserControlEmployeeHistory : UserControl
    {

        private DataAccess da;

        private DataAccess Da { get; set; }
        public UserControlEmployeeHistory()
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
            DataSet ds = this.Da.ExecuteQuery(sql);

            this.dgvEBilling.AutoGenerateColumns = false;
            this.dgvEBilling.DataSource = ds.Tables[0];
        }
    }
}
