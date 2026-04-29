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
    public partial class StockDecrease : Form
    {   DataSet ds; 
        public StockDecrease()
        {
            InitializeComponent();
        }

        private void btnIncrease_Click(object sender, EventArgs e) //btnDecrease
        {
            string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            //Create a command
            string sql = "UPDATE stock2 SET quantity=quantity-" + txtUnits.Text + " WHERE blood_group='" + txtBloodGroup.Text + "'";
            SqlCommand com = new SqlCommand(sql, con);

            int ret = com.ExecuteNonQuery();
            MessageBox.Show("Data processed successfully ", "Information",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            StockDecrease_Load(this, null);
        }

        private void StockDecrease_Load(object sender, EventArgs e)
        {
            string cs = "Data Source=DESKTOP-59LVIGS\\SQLEXPRESS;Initial Catalog=Blood_Bank1;Integrated Security=True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            //Create a command
            string sql = "SELECT * FROM stock2";
            SqlCommand com = new SqlCommand(sql, con);

            //Access data
            SqlDataAdapter dap = new SqlDataAdapter(com);
            ds = new DataSet();
            dap.Fill(ds);

            this.dataGridView1.DataSource = ds.Tables[0];

            //Disconnect from server
            con.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bm = new Bitmap(this.dataGridView1.Width, this.dataGridView1.Height);
            dataGridView1.DrawToBitmap(bm, new Rectangle(0, 0, this.dataGridView1.Width, this.dataGridView1.Height));
            e.Graphics.DrawImage(bm, 0, 0);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printDocument1.Print();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
