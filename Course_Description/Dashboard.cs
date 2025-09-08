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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Course_Description
{
    public partial class Dashboard : Form
    { 
        //define your connection string here
        private readonly string connectionString = @"Server=localhost\SQLEXPRESS;Database=CourseDescription;Integrated Security=True;";

        //define a field for username
        private string username;
        public Dashboard()
        {
            InitializeComponent();
            //initialize the username field with the logged-in username
            //fullname
            username = Login.loggedin_usname;
        }
        public void SetUsername(string username)
        {
            user_loggedIn.Text = username;
        }
        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void CdescBtn_Click(object sender, EventArgs e)
        {
           this.Hide();
           CourseDescription courseDescription = new CourseDescription();
           courseDescription.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            //clear the logged in username
            Login.loggedin_usname = null;
            //show login form after logout
            Login loginForm = new Login();
            loginForm.Show();

            this.Close();
        }

        private void certBtn_Click(object sender, EventArgs e)
        {

        }

        private void actLogBtn_Click(object sender, EventArgs e)
        {
            ActivityLog activityLog = new ActivityLog();
            activityLog.Show();
            this.Hide();
        }
    }
}
