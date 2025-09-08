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
    public partial class ActivityLog : Form
    {
        public ActivityLog()
        {
            InitializeComponent();
            Load_actLog();
        }

        readonly SqlConnection conn = new SqlConnection(@"Server=localhost\SQLEXPRESS;Database=CourseDescription;Integrated Security=True;");
        private void closeBtn_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void Load_actLog() 
        { 
            DataTable actLog_dt = new DataTable();

            string sqlQuery = @"SELECT activity AS 'Activity', 
                                act_ts AS 'Timestamp' FROM actLog
                                order by actlog_ID desc";

            SqlDataAdapter sda = new SqlDataAdapter(sqlQuery, conn);

            try
            {
                conn.Open();
                sda.Fill(actLog_dt);
                dataGV_actLog.DataSource = actLog_dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
