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
    public partial class Enrollment2 : Form
    {
        public Enrollment2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Find the container that hosts this form (Enrollment1 was added with TopLevel = false)
            var host = this.Parent;
            if (host == null)
            {
                MessageBox.Show("Parent container not found. Make sure this form was added into a container (e.g. pnlContent) before proceeding.",
                    "Container not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var enrollment = new Enrollment1
            {
                TopLevel = false,
            };

            // Add Enrollment2 to the same host panel and show it
            host.Controls.Add(enrollment);
            enrollment.BringToFront();
            enrollment.Show();

            // Remove and dispose this form from the host to avoid stacking
            host.Controls.Remove(this);
            this.Dispose();
        }

        private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void kryptonPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
