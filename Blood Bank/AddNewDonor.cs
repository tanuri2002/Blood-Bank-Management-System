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
    public partial class AddNewDonor : Form
    {
        private static int visitCounter = 0;
        public AddNewDonor()
        {
            InitializeComponent();
        }

        private void AddNewDonor_Load(object sender, EventArgs e)
        {
             
        }

        private void labelNewID_Click(object sender, EventArgs e)
        {

        }
        

        private void btnSave_Click(object sender, EventArgs e)
        {
           
                if (textBox1.Text != "" && txtName.Text != "" && txtFather.Text != "" && txtMother.Text != "" && txtMobile.Text != "" && txtGender.Text != "" && txtEmail.Text != "" && txtBloodGroup.Text != "" && txtCity.Text != "" && txtAddress.Text != "")
                {
                    //create a connection with MS SQL Server
                    string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    //sql command
                    string sql = "INSERT INTO DonorDetails(did,name,fname,mname,dob,mobile,gender,email,bloodgroup,city,daddress) VALUES(@did,@name,@fname ,@mname ,@dob ,@mobile ,@gender,@email,@bloodgroup,@city,@address)";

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
                    com.Parameters.AddWithValue("@did", this.textBox1.Text);
                    com.Parameters.AddWithValue("@name", this.txtName.Text);
                    com.Parameters.AddWithValue("@fname", this.txtFather.Text);
                    com.Parameters.AddWithValue("@mname", this.txtMother.Text);
                    com.Parameters.AddWithValue("@dob", (Convert.ToDateTime(txtDOB.Text)));
                    com.Parameters.AddWithValue("@mobile", this.txtMobile.Text);
                    com.Parameters.AddWithValue("@gender", this.txtEmail.Text);
                    com.Parameters.AddWithValue("@email", this.txtEmail.Text);
                    com.Parameters.AddWithValue("@bloodgroup", this.txtBloodGroup.Text);
                    com.Parameters.AddWithValue("@city", this.txtCity.Text);
                    com.Parameters.AddWithValue("@address", this.txtAddress.Text);



                    //Execute Query
                    int ret = com.ExecuteNonQuery();
                    MessageBox.Show("No of records added: " + ret, "Information",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                    //Disconnect from server
                    con.Close();
                }
                else
                {
                    MessageBox.Show("Fill all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            txtName.Clear();
            txtFather.Clear();
            txtMother.Clear();
            txtDOB.ResetText();
            txtMobile.Clear();
            txtGender.ResetText();
            txtEmail.Clear();
            txtBloodGroup.ResetText();
            txtCity.Clear();
            txtAddress.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddNewDonor_Load_1(object sender, EventArgs e)
        {
            visitCounter++; // Increase each time a form is loaded
            textBox1.Text = visitCounter.ToString("000"); // Format the counter
            
        }

        private void txtEmail_Validated(object sender, EventArgs e)
        {

        }
        private void txtEmail_Validating(object sender, EventArgs e)
        {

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
