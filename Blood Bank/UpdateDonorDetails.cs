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
    public partial class UpdateDonorDetails : Form
    {
        public UpdateDonorDetails()
        {
            InitializeComponent();
        }

        private void UpdateDonorDetails_Load(object sender, EventArgs e)
        {
            txtDonorID.Clear();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //Create a connection with MS SQL Server
            string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            //Create a command
            string sql = "SELECT name,fname,mname,dob,mobile,gender,email,bloodgroup,city,daddress FROM DonorDetails WHERE did=@did";
            SqlCommand com = new SqlCommand(sql, con);
            com.Parameters.AddWithValue("@did", this.txtDonorID.Text);


            //Access data
            SqlDataReader dr = com.ExecuteReader();
            dr.Read();

            //Bind data with controls
            this.txtName.Text = dr.GetValue(0).ToString();
            this.txtFather.Text = dr.GetValue(1).ToString();
            this.txtMother.Text = dr.GetValue(2).ToString();
            this.dateTimePicker1.Text = dr.GetValue(3).ToString();
            this.txtMobile.Text = dr.GetValue(4).ToString();
            this.txtGender.Text = dr.GetValue(5).ToString();
            this.txtEmail.Text = dr.GetValue(6).ToString();
            this.txtBloodGroup.Text = dr.GetValue(7).ToString();
            this.txtCity.Text = dr.GetValue(8).ToString();
            this.txtAddress.Text = dr.GetValue(9).ToString();

            //Disconnect from server
            con.Close();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void txtDonorID_TextChanged(object sender, EventArgs e)
        {
            if(txtDonorID.Text=="")
            {
                txtName.Clear();
                txtFather.Clear();
                txtMother.Clear();
                dateTimePicker1.ResetText();
                txtMobile.Clear();
                txtGender.ResetText();
                txtEmail.Clear();
                txtBloodGroup.ResetText();
                txtCity.Clear();
                txtAddress.Clear();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtDonorID.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        { 
            string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "UPDATE DonorDetails SET name=@name,fname=@fname,mname=@mname,dob=@dob,mobile=@mobile,gender=@gender,email=@email,bloodgroup=@blood,city=@city,daddress=@address WHERE did=@did";
            
            // Validate email address
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate mobile number
            if (!IsValidMobileNumber(txtMobile.Text))
            {
                MessageBox.Show("Please enter a valid mobile number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SqlCommand com = new SqlCommand(sql, con);

            com.Parameters.AddWithValue("@did", this.txtDonorID.Text);
            com.Parameters.AddWithValue("@name", this.txtName.Text);
            com.Parameters.AddWithValue("@fname", this.txtFather.Text);
            com.Parameters.AddWithValue("@mname", this.txtMother.Text);
            com.Parameters.AddWithValue("@dob", this.dateTimePicker1.Text);
            com.Parameters.AddWithValue("@mobile", this.txtMobile.Text);
            com.Parameters.AddWithValue("@gender", this.txtGender.Text);
            com.Parameters.AddWithValue("@email", this.txtEmail.Text);
            com.Parameters.AddWithValue("@blood", this.txtBloodGroup.Text);
            com.Parameters.AddWithValue("@city", this.txtCity.Text);
            com.Parameters.AddWithValue("@address", this.txtAddress.Text);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("No of records added: " + ret, "Information",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            txtDonorID.Clear();


            con.Close();


        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        private bool IsValidMobileNumber(string number)
        {
            return number.Length == 10 && number.All(char.IsDigit);
        }
    }
}
