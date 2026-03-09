using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentEnrollmentDraft
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void nightControlBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void btnEnrollmentForm_Click(object sender, EventArgs e)
        {
            Enrollment1 enrollment = new Enrollment1();
            enrollment.TopLevel = false;
            pnlContent.Controls.Add(enrollment);
            enrollment.BringToFront();
            enrollment.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Home h = new Home();
            h.TopLevel = false;
            pnlContent.Controls.Add(h);
            h.BringToFront();
            h.Show();

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
