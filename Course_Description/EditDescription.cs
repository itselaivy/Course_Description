using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Course_Description
{ 
    public partial class EditDescription : Form
    {
        private string courseCodeValue;
        public EditDescription(string courseCodeValue)
        {
            InitializeComponent();
            this.courseCodeValue = courseCodeValue;
            EditDescription_Load(courseCodeValue);

            //Attach the TextChanged event handler to the TextBox
            txtCourseCode.TextChanged += courseDetails_TextChanged;
            txtCourseName.TextChanged += courseDetails_TextChanged;
            txtCourseUnits.TextChanged += courseDetails_TextChanged;
            txtHrSem.TextChanged += courseDetails_TextChanged;
            txtDesc.TextChanged += courseDetails_TextChanged;
        }

        private void EditDescription_Load(string courseCodeValue)
        {
            string connectionString = @"Server=localhost\SQLEXPRESS;Database=CourseDescription;Integrated Security=True;";

            // SQL query to fetch the course details based on course code
            string sqlQuery = "SELECT course_code, course_name, course_credit, course_hours, course_desc " +
                              "FROM courseDesc WHERE course_code = @CourseCode";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@CourseCode", courseCodeValue);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Populate the text boxes with the retrieved data
                                txtCourseCode.Text = reader["course_code"].ToString();
                                txtCourseName.Text = reader["course_name"].ToString();
                                txtCourseUnits.Text = reader["course_credit"].ToString();
                                txtHrSem.Text = reader["course_hours"].ToString();
                                txtDesc.Text = reader["course_desc"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No course found with the given course code.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void courseDetails_TextChanged(object sender, EventArgs e)
        {
            //Enable the button when any TextBox content changes
            saveChangesBtn.Enabled = true;
            
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cancel_Btn_Click(object sender, EventArgs e)
        {
            this.Hide();
            CourseDescription courseDescription = new CourseDescription();
            courseDescription.Show();
        }

        private void txtCourseCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void saveChangesBtn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=LORREIN\SQLEXPRESS;Database=CourseDescription;Integrated Security=True;";

            // SQL query to update the course details based on course code
            string sqlQuery = "UPDATE courseDesc SET course_name = @CourseName, course_credit = @CourseUnits, " +
                              "course_hours = @CourseHours, course_desc = @CourseDesc WHERE course_code = @CourseCode";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        // Set the parameters with the updated values from the text boxes
                        cmd.Parameters.AddWithValue("@CourseCode", txtCourseCode.Text);
                        cmd.Parameters.AddWithValue("@CourseName", txtCourseName.Text);
                        cmd.Parameters.AddWithValue("@CourseUnits", txtCourseUnits.Text);
                        cmd.Parameters.AddWithValue("@CourseHours", txtHrSem.Text);
                        cmd.Parameters.AddWithValue("@CourseDesc", txtDesc.Text);

                        // Execute the query and check if any rows were affected
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Changes saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            saveChangesBtn.Enabled = false; // Disable the button after saving
                        }
                        else
                        {
                            MessageBox.Show("No changes were made.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void saveChangesBtn_EnabledChanged(object sender, EventArgs e)
        {
            if (saveChangesBtn.Enabled)
            {
                saveChangesBtn.BackColor = System.Drawing.Color.ForestGreen;
                saveChangesBtn.ForeColor = SystemColors.ButtonFace;
            }
            else
            {
                saveChangesBtn.BackColor = System.Drawing.Color.DarkOliveGreen;
                saveChangesBtn.ForeColor= SystemColors.ButtonFace;
            }
        }
    }
}
