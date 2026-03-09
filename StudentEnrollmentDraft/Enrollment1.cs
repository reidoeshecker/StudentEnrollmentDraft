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
    public partial class Enrollment1 : Form
    {
        public Enrollment1()
        {
            InitializeComponent();
        }

        private void txtSearchSubject_Enter(object sender, EventArgs e)
        {
            if (txtSearchSubject.Text == "Search Subject")
            {
                txtSearchSubject.Text = "";
                txtSearchSubject.ForeColor = Color.Black;
            }
        }

        private void txtSearchSubject_Leave(object sender, EventArgs e)
        {
            if (txtSearchSubject.Text == "")
            {
                txtSearchSubject.Text = "Search Subject";
                txtSearchSubject.ForeColor = Color.Gray;
            }
        }

        private void Enrollment_Load(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            // Find the container that hosts this form (Enrollment1 was added with TopLevel = false)
            var host = this.Parent;
            if (host == null)
            {
                MessageBox.Show("Parent container not found. Make sure this form was added into a container (e.g. pnlContent) before proceeding.",
                    "Container not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var enrollment = new Enrollment2
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None
            };

            // Add Enrollment2 to the same host panel and show it
            host.Controls.Add(enrollment);
            enrollment.BringToFront();
            enrollment.Show();

            // Remove and dispose this form from the host to avoid stacking
            host.Controls.Remove(this);
            this.Dispose();
        }
    }
}
