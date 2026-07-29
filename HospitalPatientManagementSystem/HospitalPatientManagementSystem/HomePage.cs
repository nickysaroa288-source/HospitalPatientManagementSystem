using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HospitalPatientManagementSystem
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void loadDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InsertPatientData form = new InsertPatientData(); // open your insert form
            form.ShowDialog(); // show the form as a dialog
        }

        private void loadDataToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LoadPatientData form = new LoadPatientData(); // open your load form
            form.ShowDialog(); // show the form as a dialog
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            lblTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy HH:mm:ss");
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}

