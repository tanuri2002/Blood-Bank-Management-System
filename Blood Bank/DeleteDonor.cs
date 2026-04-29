using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Blood_Bank
{
    public partial class DeleteDonor : Form
    {   DataSet ds;
        public DeleteDonor()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtDonorID.Text != "")
            {
                //Create a connection with MS SQL Server
                string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                //Create a command
                string sql = "SELECT name,fname,mname,dob,mobile,gender,email,bloodgroup,city,daddress FROM DonorDetails WHERE did=@did";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@did", this.txtDonorID.Text);
                ds = new DataSet();

                //Access data
                SqlDataReader dr = com.ExecuteReader();
                
                if (dr.Read())
                {
                    //Bind data with controls

                    this.txtName.Text = dr.GetValue(0).ToString();
                    this.txtFather.Text = dr.GetValue(1).ToString();
                    this.txtMother.Text = dr.GetValue(2).ToString();
                    this.txtDOB.Text = dr.GetValue(3).ToString();
                    this.txtMobile.Text = dr.GetValue(4).ToString();
                    this.txtGender.Text = dr.GetValue(5).ToString();
                    this.txtEmail.Text = dr.GetValue(6).ToString();
                    this.txtBloodGroup.Text = dr.GetValue(7).ToString();
                    this.txtCity.Text = dr.GetValue(8).ToString();
                    this.txtAddress.Text = dr.GetValue(9).ToString();
                }

                else
                {
                    MessageBox.Show("No record exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDonorID.Clear();
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtDonorID.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)==DialogResult.OK) ;
            {
                //Create a connection with MS SQL Server
                string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                //Create a command
                string sql = "DELETE FROM DonorDetails WHERE did="+txtDonorID.Text+"";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@did", this.txtDonorID.Text);

                int ret = com.ExecuteNonQuery();
                MessageBox.Show("Record deleted successfully", "Information",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                con.Close();

            }
        }

        private void txtDonorID_TextChanged(object sender, EventArgs e)
        {
            if(txtDonorID.Text == "")
            {
                txtName.Clear();
                txtFather.Clear();
                txtMother.Clear();
                txtDOB.Clear();
                txtMobile.Clear();
                txtGender.Clear();
                txtEmail.Clear();
                txtBloodGroup.Clear();
                txtCity.Clear();
                txtAddress.Clear();

            }
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
