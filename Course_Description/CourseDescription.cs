using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.pdf.draw;


namespace Course_Description
{
    public partial class CourseDescription : Form
    {
        public CourseDescription()
        {
            InitializeComponent();
            Load_CDrecords();
        }

        //sql connection
        readonly SqlConnection conn = new SqlConnection(@"Server=localhost\SQLEXPRESS;Database=CourseDescription;Integrated Security=True;");

        private void CourseDescription_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'courseDescriptionDataSet1.courseDesc' table. You can move, or remove it, as needed.
            this.courseDescTableAdapter.Fill(this.courseDescriptionDataSet.courseDesc);

        }

        private void Load_CDrecords()
        {
            DataTable dt_CDrecords = new DataTable();


            string sqlQuery = @"
                SELECT 
                    cd.course_code AS 'Course Code', 
                    cd.course_name AS 'Course Name', 
                    cd.course_credit AS 'Credit', 
                    cd.course_hours AS 'Hours/Semester',
                    cd.course_prereq AS 'Prerequisite',
                    cd.course_desc AS 'Description'
                FROM courseDesc cd
                INNER JOIN (
                    SELECT course_code, MAX(date_added) AS latest_date
                    FROM courseDesc
                    GROUP BY course_code
                ) latest ON cd.course_code = latest.course_code AND cd.date_added = latest.latest_date";

            SqlDataAdapter sda = new SqlDataAdapter(sqlQuery, conn);

            try
            {
                conn.Open();
                sda.Fill(dt_CDrecords);
                dataGV_CD.DataSource = dt_CDrecords;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            { 
                conn.Close();
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard cdDashboard = new Dashboard();
            cdDashboard.Show();
        }



        private void deleteBtn_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (dataGV_CD.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this course?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            // Get the course code of the selected row
            DataGridViewRow selectedRow = dataGV_CD.SelectedRows[0];
            string courseCode = selectedRow.Cells["Course Code"].Value.ToString();

            string deleteQuery = "DELETE FROM courseDesc WHERE course_code = @CourseCode";

            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
            {
                try
                {
                    conn.Open();
                    cmd.Parameters.AddWithValue("@CourseCode", courseCode);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Course deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Load_CDrecords(); // Refresh the data grid view to show updated data
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn.Close();
                }
            }
        }


        private void AddDescBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddCourse addCourse = new AddCourse();
            addCourse.Show();

            
        }

        private void editDescBtn_Click(object sender, EventArgs e)
        {
            if (dataGV_CD.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (dataGV_CD.SelectedRows.Count == 1)
            {
                DataGridViewRow selectedRows = dataGV_CD.SelectedRows[0];
                DataRowView rowViewSelection = (DataRowView)selectedRows.DataBoundItem;
                DataRow rowSelection = rowViewSelection.Row;

                string courseCodeValue = rowSelection["Course Code"].ToString();
                EditDescription editDescription = new EditDescription(courseCodeValue); 
                editDescription.Show();
            }   
        }

        private void courseDescBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void Import_Click(object sender, EventArgs e)
        {

        }

        private void exportBtn_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected
            if (dataGV_CD.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to export.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the selected row
            DataGridViewRow selectedRow = dataGV_CD.SelectedRows[0];
            DataRowView rowView = (DataRowView)selectedRow.DataBoundItem;
            DataRow row = rowView.Row;

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = "SelectedRowExport.pdf"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Create a new PDF document
                Document document = new Document();
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(saveFileDialog.FileName, FileMode.Create));
                document.Open();

                // Add a title to the document
                Paragraph title = new Paragraph("COURSE DESCRIPTION", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11))
                {
                    Alignment = Element.ALIGN_CENTER
                };
                document.Add(title);
                document.Add(new Paragraph("\n\n"));

                foreach (DataGridViewRow selectedRows in dataGV_CD.SelectedRows)
                {
                    DataRowView rowViewSelection = (DataRowView)selectedRows.DataBoundItem;
                    DataRow rowSelection = rowViewSelection.Row;

                    // Create an invisible table with 2 columns
                    PdfPTable table = new PdfPTable(2);
                    table.WidthPercentage = 100;
                    table.DefaultCell.Border = PdfPCell.NO_BORDER;

                    // Set the widths of the columns
                    float[] columnWidths = new float[] { 20f, 80f }; // 30% for the first column, 70% for the second column
                    table.SetWidths(columnWidths);

                    // Add the data from the DataTable to the document
                    table.AddCell(new Phrase(rowSelection["Course Code"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11)));
                    table.AddCell(new Phrase(rowSelection["Course Name"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11)));

                    table.AddCell(new Phrase("Credit", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11)));
                    table.AddCell(new Phrase(rowSelection["Credit"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11)));

                    table.AddCell(new Phrase("Hours/Semester", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11)));
                    table.AddCell(new Phrase(rowSelection["Hours/Semester"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11)));

                    document.Add(table);
                    document.Add(new Paragraph("\n"));

                    // Add description
                    Paragraph descParagraph = new Paragraph(rowSelection["Description"].ToString(), FontFactory.GetFont(FontFactory.HELVETICA, 11))
                    {
                        Alignment = Element.ALIGN_JUSTIFIED
                    };
                    document.Add(descParagraph);
                    document.Add(new Paragraph("\n"));
                }

                // Close the document
                document.Close();
                writer.Close();

                MessageBox.Show("PDF Exported Successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void exportAllBtn_Click(object sender, EventArgs e)
        {

        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            Load_CDrecords(); // Reload the data to refresh the DataGridView
            MessageBox.Show("Data refreshed successfully.", "Refreshed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
