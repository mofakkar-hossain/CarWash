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
    public partial class UserControlEmployeeServices : UserControl
    {
        private DataAccess da;

        private DataAccess Da { get; set; }

        public UserControlEmployeeServices()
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
        public void populateGridView(string sql = "select * from Serviceinfo ;")
        {
            DataSet ds = this.Da.ExecuteQuery(sql);

            this.dgvEServices.AutoGenerateColumns = false;
            this.dgvEServices.DataSource = ds.Tables[0];
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           /* try
            {
                var sql = "insert into Billinginfo values('b-" + this.dgvEServices.CurrentRow.Cells[0].Value.ToString() + "', '" + this.dgvEServices.CurrentRow.Cells[0].Value.ToString() + "', '" + this.dgvEServices.CurrentRow.Cells[0].Value.ToString() + "', '" this.dgvEServices.CurrentRow.Cells[0].Value.ToString() +"', ;'";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Service Has Been Added");
                else
                    MessageBox.Show("Service Can't be added properly");

                this.populateGridView();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occored\n" + exc.Message);
            }*/
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
