using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Blood_Bank
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void searchBloodDonorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 fm = new Form1();
            fm.Show();
        }

        private void addNewDonorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewDonor form = new AddNewDonor();
            form.Show(); //Displaying Form1
        }

        private void donorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void updateDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateDonorDetails form = new UpdateDonorDetails();
            form.Show();
        }

        private void allDonorDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllDonorDetails form = new AllDonorDetails();
            form.Show();
        }

        private void locationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchBloodDonorAddress form = new SearchBloodDonorAddress();
            form.Show();
        }

        private void increaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StockIncrease form= new StockIncrease();
            form.Show();
        }

        private void decreaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StockDecrease form = new StockDecrease();
            form.Show();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StockDetails form = new StockDetails();
            form.Show();
        }

        private void deleteDonorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DeleteDonor form = new DeleteDonor();
            form.Show();
        }

        private void bloodGroupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchBlooodDonorBllodGroup form = new SearchBlooodDonorBllodGroup();
            form.Show();
        }

        private void addressToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchBloodDonorAddress form = new SearchBloodDonorAddress();
            form.Show();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
