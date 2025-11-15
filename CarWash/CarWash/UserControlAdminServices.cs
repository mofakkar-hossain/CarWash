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
    public partial class UserControlAdminServices : UserControl
    {
        private DataAccess da;

        private DataAccess Da { get; set; }

        public UserControlAdminServices()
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
            try
            {
                DataSet ds = this.Da.ExecuteQuery(sql);

                this.dgvServices.AutoGenerateColumns = false;
                this.dgvServices.DataSource = ds.Tables[0];
            }

            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
            
        }

        public void ClearIndex()
        {
            this.txtserviceID.Clear();
            this.txtServiceName.Clear();
            this.txtServicePrice.Clear();
            this.txtDuration.Clear();
            this.txtAvailibility.Clear();
            this.txtDescription.Clear();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            try
            {
                var sql = "insert into Serviceinfo values('" + this.txtserviceID.Text + "', '" + this.txtServiceName.Text + "', '" + this.txtServicePrice.Text + "', '" + this.txtDuration.Text + "', '" + this.txtAvailibility.Text + "','" + this.txtDescription.Text + "');";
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
            }
            ClearIndex();
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            try
            {
                this.populateGridView();
            }

            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
        }

        private void dgvServices_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                this.txtserviceID.Text = this.dgvServices.CurrentRow.Cells["ServiceID"].Value.ToString();
                this.txtServiceName.Text = this.dgvServices.CurrentRow.Cells["ServiceName"].Value.ToString();
                this.txtServicePrice.Text = this.dgvServices.CurrentRow.Cells["ServicePrice"].Value.ToString();
                this.txtDuration.Text = this.dgvServices.CurrentRow.Cells["ServiceDuration"].Value.ToString();
                this.txtAvailibility.Text = this.dgvServices.CurrentRow.Cells["ServiceAvailability"].Value.ToString();
                this.txtDescription.Text = this.dgvServices.CurrentRow.Cells["ServiceDescription"].Value.ToString();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has been Occured\n" + exc);
            }

        }

        private void lblDelete_Click(object sender, EventArgs e)
        {
            try
            {

                DialogResult res = MessageBox.Show("Are You Sure To Remove The Employee?", "Attention", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (res == DialogResult.No)
                    return;

                var id = this.dgvServices.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvServices.CurrentRow.Cells[1].Value.ToString();

                var query = "delete from Serviceinfo where ServiceID = '" + id + "';";
                var count = this.Da.ExecuteDMLQuery(query);

                if (count == 1)
                    MessageBox.Show(name.ToUpper() + " Has Been Removed");
                else
                    MessageBox.Show("Service Can't be Removed");

                this.populateGridView();


            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occored\n" + exc.Message);
            }
        }

        private void dgvServices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var query = "select * from Serviceinfo where ServiceName like '" + this.txtServiceName.Text + "%';";
                this.populateGridView(query);
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
        }

        private void dgvServices_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                this.txtserviceID.Text = this.dgvServices.CurrentRow.Cells["ServiceID"].Value.ToString();
                this.txtServiceName.Text = this.dgvServices.CurrentRow.Cells["ServiceName"].Value.ToString();
                this.txtServicePrice.Text = this.dgvServices.CurrentRow.Cells["ServicePrice"].Value.ToString();
                this.txtDuration.Text = this.dgvServices.CurrentRow.Cells["ServiceDuration"].Value.ToString();
                this.txtAvailibility.Text = this.dgvServices.CurrentRow.Cells["ServiceAvailability"].Value.ToString();
                this.txtDescription.Text = this.dgvServices.CurrentRow.Cells["ServiceDescription"].Value.ToString();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has been Occured\n" + exc);
            }
        }

        private void lblEdit_Click(object sender, EventArgs e)
        {
            try
            {
                var query = "Update Serviceinfo set ServiceName = '" + this.txtServiceName.Text + "',ServicePrice = '" + this.txtServicePrice.Text + "',ServiceDuration = '" + this.txtDuration.Text + "', ServiceAvailability = '" + this.txtAvailibility.Text + "', ServiceDescription = '" + this.txtDescription.Text + "' where ServiceID = '" + this.txtserviceID.Text + "';";
                var count = this.Da.ExecuteDMLQuery(query);

                if (count == 1)
                    MessageBox.Show("Service Details Have been modified");
                else
                    MessageBox.Show("Nothing to modify");

                this.populateGridView();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
            ClearIndex();
        }

        private void UserControlAdminServices_Load(object sender, EventArgs e)
        {

        }
    }
}
