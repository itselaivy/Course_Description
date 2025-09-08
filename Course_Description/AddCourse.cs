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
    public partial class AddCourse: Form
    {
        public AddCourse()
        {
            InitializeComponent();
        }


        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            CourseDescription courseDescription = new CourseDescription(); 
            courseDescription.Show();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(courseCode.Text) &&
                    !string.IsNullOrEmpty(courseName.Text) &&
                    !string.IsNullOrEmpty(courseUnits.Text) &&
                    !string.IsNullOrEmpty(hoursSem.Text) &&
                    !string.IsNullOrEmpty(courseDesc.Text))
            {
                InsertRecord();

                CourseDescription courses = new CourseDescription();
                courses.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InsertRecord()
        {
            //db connection
            string connectionString = @"Server=localhost\SQLEXPRESS;Database=CourseDescription;Integrated Security=True;";

            string sqlQuery = "INSERT INTO courseDesc (course_code, course_name, course_credit, course_hours, course_desc, date_added) " +
                              "VALUES (@CourseCode, @CourseName, @CourseCredit, @CourseHours, @CourseDesc, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@CourseCode", courseCode.Text);
                        cmd.Parameters.AddWithValue("@CourseName", courseName.Text);
                        cmd.Parameters.AddWithValue("@CourseCredit", courseUnits.Text);
                        cmd.Parameters.AddWithValue("@CourseHours", hoursSem.Text);
                        cmd.Parameters.AddWithValue("@CourseDesc", courseDesc.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    }
}
