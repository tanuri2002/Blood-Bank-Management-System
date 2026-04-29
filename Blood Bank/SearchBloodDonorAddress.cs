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
    public partial class SearchBloodDonorAddress : Form
    {   DataSet ds;
        public SearchBloodDonorAddress()
        {
            InitializeComponent();
        }

        private void SearchBloodDonorAddress_Load(object sender, EventArgs e)
        {
            string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            //Create a command
            string sql = "SELECT * FROM DonorDetails ";
            SqlCommand com = new SqlCommand(sql, con);
            com.Parameters.AddWithValue("@address", this.txtAddress.Text);


            //Access data
            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);

            //Bind data with controls

            this.dataGridView1.DataSource = ds.Tables[0];

            //Disconnect from server
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e) //btnClose
        {
            this.Close();
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {
           if(txtAddress.Text != "")
            {

                string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = "SELECT * FROM DonorDetails WHERE daddress LIKE '"+txtAddress.Text+"%' or daddress LIKE '"+txtAddress.Text+"%'" ;
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@address", this.txtAddress.Text);

                SqlDataAdapter dap = new SqlDataAdapter(com);
                ds = new DataSet();
                dap.Fill(ds);

                this.dataGridView1.DataSource = ds.Tables[0];

                con.Close();


            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printDocument1.Print();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bm = new Bitmap(this.dataGridView1.Width, this.dataGridView1.Height);
            dataGridView1.DrawToBitmap(bm, new Rectangle(0, 0, this.dataGridView1.Width, this.dataGridView1.Height));
            e.Graphics.DrawImage(bm, 0, 0);
        }
    }
    
}
