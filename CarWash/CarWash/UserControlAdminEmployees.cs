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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CarWash
{
    public partial class UserControlAdminEmployees : UserControl
    {
        private DataAccess da;

        private DataAccess Da { get; set; }

        public UserControlAdminEmployees()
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
        public void populateGridView(string sql = "select * from Userinfo where UserRole != 'manager';")
        {
            try
            {
                DataSet ds = this.Da.ExecuteQuery(sql);
                this.AutoIdGenerate();

                this.dgvUser.AutoGenerateColumns = false;
                this.dgvUser.DataSource = ds.Tables[0];
            }

            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
            
        }
        
        private void AutoIdGenerate()
        {
            var sq1 = "select * from Userinfo order by UserID desc;";
            var dt = this.Da.ExecuteQueryTable(sq1);
            var oldId = dt.Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            int num = Convert.ToInt32(temp[1]);
            string newId = "e-" + (++num).ToString("d3");  
        }
        public void ClearIndex()
        {
            this.txtAdminUserName.Clear();

            this.txtAdminNid.Clear();
            this.txtAdminEmail.Clear();
            this.txtAdminRole.Clear();
            this.txtAdminUserPass.Clear();
            this.txtAdminNid.Clear();
            this.dgvUser.ClearSelection();
            this.txtAdminUserID.Clear();
            //this.AutoIdGenerate();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnShow_Click(object sender, EventArgs e)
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

        private void label10_Click(object sender, EventArgs e)
        {
            try
            {
                var query = "select * from Userinfo where Username like '" + this.txtAdminUserName.Text + "%';";
                this.populateGridView(query);
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
            
        }

        private void txtAdminUserName_TextChanged(object sender, EventArgs e)
        {
           
        }
        
        private void label7_Click(object sender, EventArgs e)
        {
            try
            {
                var sql = "insert into Userinfo values('" + this.txtAdminUserID.Text + "', '" + this.txtAdminUserPass.Text + "', '" + this.txtAdminUserName.Text + "', '" + this.txtAdminEmail.Text + "', '" + this.txtAdminRole.Text + "','"+this.txtAdminNid.Text + "');";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Employee Has Been Added");
                else
                    MessageBox.Show("Employee Can't be added properly");
                    
                this.populateGridView();
            }
            catch(Exception exc) 
            {
                MessageBox.Show("An Error Has Occored\n" + exc.Message);
            }
            ClearIndex();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void UserControlAdminEmployees_Load(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            try
            {
                
                DialogResult res = MessageBox.Show("Are You Sure To Remove The Employee?","Attention",MessageBoxButtons.YesNo,MessageBoxIcon.Exclamation);
                if (res == DialogResult.No)
                    return;
                
                var id = this.dgvUser.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvUser.CurrentRow.Cells[1].Value.ToString();
                
                var query = "delete from Userinfo where UserId = '"+ id +"';";
                var count = this.Da.ExecuteDMLQuery(query);

                if (count == 1)
                    MessageBox.Show(name.ToUpper() + " Has Been Removed");
                else
                    MessageBox.Show("Employee Can't be Removed");

                this.populateGridView();


            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has Occored\n" + exc.Message);
            }
            ClearIndex();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            try
            {
                var query = "Update Userinfo set UserName = '" + this.txtAdminUserName.Text + "',UserPass = '" + this.txtAdminUserPass.Text + "',UserEmail = '" + this.txtAdminEmail.Text + "', UserRole = '" + this.txtAdminRole.Text + "', UserNid = '" + this.txtAdminNid.Text + "' where userID = '"+ this.txtAdminUserID.Text +"';";
                var count = this.Da.ExecuteDMLQuery(query);

                if (count == 1)
                    MessageBox.Show("Employee Details Have been modified");
                else
                    MessageBox.Show("Nothing to modify");

                this.populateGridView();
            }
            catch(Exception exc) 
            {
                MessageBox.Show("An Error Has Occured\n" + exc.Message);
            }
            ClearIndex();
        }

        private void dgvUser_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                this.txtAdminUserName.Text = this.dgvUser.CurrentRow.Cells["UserName"].Value.ToString();
                this.txtAdminUserPass.Text = this.dgvUser.CurrentRow.Cells["UserPass"].Value.ToString();
                this.txtAdminUserID.Text = this.dgvUser.CurrentRow.Cells["UserID"].Value.ToString();
                this.txtAdminEmail.Text = this.dgvUser.CurrentRow.Cells["UserEmail"].Value.ToString();
                this.txtAdminRole.Text = this.dgvUser.CurrentRow.Cells["role"].Value.ToString();
                this.txtAdminNid.Text = this.dgvUser.CurrentRow.Cells["nid"].Value.ToString();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An Error Has been Occured\n" + exc);
            }
            
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dgvUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
