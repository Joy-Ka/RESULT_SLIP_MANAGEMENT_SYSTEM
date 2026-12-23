using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RESULT_SLIP_MANAGEMENT_SYSTEM
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        //Opens the form which will be used to input the student and the unit marks
        private void btnInput_Details_Click(object sender, EventArgs e)
        {

            frmInput_Details form = new frmInput_Details();

            form.Show();
        }

        private void btnView_Details_Click(object sender, EventArgs e)
        {

            frmView_Results form = new frmView_Results();

            form.Show();

        }

        // For closing the dashboard
        private void btnClose_Click(object sender, EventArgs e)
        {

            Application.Exit();

        }

      
    }
}
