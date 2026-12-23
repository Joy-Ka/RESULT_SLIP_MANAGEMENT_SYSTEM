using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace RESULT_SLIP_MANAGEMENT_SYSTEM
{
    public partial class frmView_Results : Form
    {
        //Dceclaraion of the Connection Statement
        private const string ConnString = "server = localhost; port = 3307; database = result_slip_management; username = root; password = Jace102020.;";
        public frmView_Results()
        {
            InitializeComponent();

            //Loads the data when the form is opened
            this.Load += (s, e) => LoadResults();
        }

        //Function to load the results onto the data grid view
        private void LoadResults()
        {

            // Retrieves the data from the database using the select statement
            string query = "SELECT * FROM results";

            try
            {

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, ConnString))
                {

                    DataTable table = new DataTable();

                    //Opens and closes the database connection
                    adapter.Fill(table);

                    //Displays the rows
                    dgvView_Results.DataSource = table;

                    dgvView_Results.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                }

                foreach (DataGridViewColumn column in dgvView_Results.Columns)
                {
                    if (column.DataPropertyName.EndsWith("_marks"))
                        column.HeaderText = "Marks Awarded";
                    else
                        column.HeaderText = column.DataPropertyName.Replace("_name", "");
                }

            }

            catch (MySqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

        }

        //Updates the data in the database via the Data Grid View
        private void btnUpdate_Click(object sender, EventArgs e)
        {

            dgvView_Results.EndEdit();

            DataGridViewRow row = dgvView_Results.CurrentRow;
            if (row == null) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnString))
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "UPDATE results SET " +
                        "unit1_name = @name1, unit1_marks = @marks1, " +
                        "unit2_name = @name2, unit2_marks = @marks2, " +
                        "unit3_name = @name3, unit3_marks = @marks3, " +
                        "unit4_name = @name4, unit4_marks = @marks4, " +
                        "unit5_name = @name5, unit5_marks = @marks5, " +
                        "unit6_name = @name6, unit6_marks = @marks6, " +
                        "unit7_name = @name7, unit7_marks = @marks7 " +
                        "WHERE reg_no = @reg", conn);

                    cmd.Parameters.AddWithValue("@name1", row.Cells["unit1_name"].Value);
                    cmd.Parameters.AddWithValue("@marks1", row.Cells["unit1_marks"].Value);
                    cmd.Parameters.AddWithValue("@name2", row.Cells["unit2_name"].Value);
                    cmd.Parameters.AddWithValue("@marks2", row.Cells["unit2_marks"].Value);
                    cmd.Parameters.AddWithValue("@name3", row.Cells["unit3_name"].Value);
                    cmd.Parameters.AddWithValue("@marks3", row.Cells["unit3_marks"].Value);
                    cmd.Parameters.AddWithValue("@name4", row.Cells["unit4_name"].Value);
                    cmd.Parameters.AddWithValue("@marks4", row.Cells["unit4_marks"].Value);
                    cmd.Parameters.AddWithValue("@name5", row.Cells["unit5_name"].Value);
                    cmd.Parameters.AddWithValue("@marks5", row.Cells["unit5_marks"].Value);
                    cmd.Parameters.AddWithValue("@name6", row.Cells["unit6_name"].Value);
                    cmd.Parameters.AddWithValue("@marks6", row.Cells["unit6_marks"].Value);
                    cmd.Parameters.AddWithValue("@name7", row.Cells["unit7_name"].Value);
                    cmd.Parameters.AddWithValue("@marks7", row.Cells["unit7_marks"].Value);
                    cmd.Parameters.AddWithValue("@reg", row.Cells["reg_no"].Value);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Record updated.");
                LoadResults();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }
        }



    }
}
