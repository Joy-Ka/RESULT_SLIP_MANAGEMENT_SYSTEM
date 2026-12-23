//Connecting to the database
using MySql.Data.MySqlClient;
using System.Linq.Expressions;
using System.Windows.Markup;

namespace RESULT_SLIP_MANAGEMENT_SYSTEM
{
    public partial class frmInput_Details : Form
    {

        // Declaring the Database Connection String
        private const string ConnString = "server = localhost; port = 3307; database = result_slip_management; username = root; password = Jace102020.; ";

        public frmInput_Details()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            string first_name = txtFirst_Name.Text;
            string surname = txtSurname.Text;
            string reg_no = txtReg_No.Text;
            string course_taken = txtCourse_Taken.Text;
            string year_of_study = txtYear_Study.Text;
            string semester = txtCurrent_Semester.Text;

            //Assigning the result details data to the variables
            string unit1_name = txtName_of_unit1.Text;
            float unit1_marks = float.Parse(txtMarks_awarded_unit1.Text);

            string unit2_name = txtName_of_unit2.Text;
            float unit2_marks = float.Parse(txtMarks_awarded_unit2.Text);

            string unit3_name = txtName_of_unit3.Text;
            float unit3_marks = float.Parse(txtMarks_awarded_unit3.Text);

            string unit4_name = txtName_of_unit4.Text;
            float unit4_marks = float.Parse(txtMarks_awarded_unit4.Text);

            string unit5_name = txtName_of_unit5.Text;
            float unit5_marks = float.Parse(txtMarks_awarded_unit5.Text);

            string unit6_name = txtName_of_unit6.Text;
            float unit6_marks = float.Parse(txtMarks_awarded_unit6.Text);

            string unit7_name = txtName_of_unit7.Text;
            float unit7_marks = float.Parse(txtMarks_awarded_unit7.Text);


            // Inputting/ Adding the data in the database
            // Use the try and catch exception to identify and rectify the errors within the program
            try

            {
                //Initalizing the Database Connection String
                using (MySqlConnection conn = new MySqlConnection(ConnString))
                {

                    //Open the database connection
                    conn.Open();

                    //Using the MySql database transaction statements
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {

                        //Insert into the student's table
                        MySqlCommand students = new MySqlCommand
                            ("INSERT INTO students (first_name , surname , reg_no, course_taken, year_of_study, semester )" +
                             "VALUES (@first_name , @surname, @reg_no, @course_taken , @year_of_study , @semester)", conn, tx);

                        students.Parameters.AddWithValue("@first_name", first_name);
                        students.Parameters.AddWithValue("@surname", surname);
                        students.Parameters.AddWithValue("@reg_no", reg_no);
                        students.Parameters.AddWithValue("@course_taken", course_taken);
                        students.Parameters.AddWithValue("@year_of_study", year_of_study);
                        students.Parameters.AddWithValue("@semester", semester);

                        students.ExecuteNonQuery();

                        //Insert into the Results Table 
                        MySqlCommand results = new MySqlCommand
                            ("INSERT INTO results ( reg_no, unit1_name , unit1_marks , unit2_name , unit2_marks, unit3_name, unit3_marks , unit4_name , unit4_marks , unit5_name , unit5_marks , unit6_name , unit6_marks , unit7_name , unit7_marks)" +
                             "VALUES (@reg_no, @unit1_name , @unit1_marks , @unit2_name , @unit2_marks , @unit3_name , @unit3_marks , @unit4_name, @unit4_marks , @unit5_name , @unit5_marks , @unit6_name , @unit6_marks , @unit7_name , @unit7_marks)" ,conn ,tx);

                        results.Parameters.AddWithValue("@reg_no", reg_no);

                        results.Parameters.AddWithValue("@unit1_name", unit1_name);
                        results.Parameters.AddWithValue("@unit1_marks", unit1_marks);

                        results.Parameters.AddWithValue("@unit2_name", unit2_name);
                        results.Parameters.AddWithValue("@unit2_marks", unit2_marks);

                        results.Parameters.AddWithValue("@unit3_name", unit3_name);
                        results.Parameters.AddWithValue("@unit3_marks", unit3_marks);

                        results.Parameters.AddWithValue("@unit4_name", unit4_name);
                        results.Parameters.AddWithValue("@unit4_marks", unit4_marks);

                        results.Parameters.AddWithValue("@unit5_name", unit5_name);
                        results.Parameters.AddWithValue("@unit5_marks", unit5_marks);

                        results.Parameters.AddWithValue("@unit6_name", unit6_name);
                        results.Parameters.AddWithValue("@unit6_marks", unit6_marks);

                        results.Parameters.AddWithValue("@unit7_name", unit7_name);
                        results.Parameters.AddWithValue("@unit7_marks", unit7_marks);

                        results.ExecuteNonQuery();

                        //Saves the data in both the students and the results table
                        tx.Commit();

                    }//End of Database Transaction


                }//End of Iniatializing the Database Connection String

                //Prints if the data is correctly sent to the database
                MessageBox.Show("Record saved successfully");

            }//End of the Try Statement

            //Incase there is an error , then the error would be captured and displayed through the use of a MessageBox
            catch (MySqlException ex)
            {

                MessageBox.Show(" Database Error : " + ex.Message);

            }//End of Catch Statement Statement

        }//End of the events that would happen within the button submit


        //For closing the form
        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();

        }//End of the events tied with the button close

    }//End of Code of the form inputDetails

}//End of Code of the namespace result slip management in the inputDetails Form