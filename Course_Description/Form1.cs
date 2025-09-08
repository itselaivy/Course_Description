using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Course_Description
{
    public partial class Login : Form

    {
        public static string loggedin_usname { get; set; }

        public Login()
        {
            InitializeComponent();
            this.AcceptButton = Submit;
        }

        //SQL Connection
        readonly SqlConnection conn = new SqlConnection(@"Server=localhpst\SQLEXPRESS;Database=CourseDescription;Integrated Security=True;");

        private void Submit_Click(object sender, EventArgs e)
        {

            String username, userpass;
            username = txt_username.Text;
            userpass = txt_userpass.Text;

            try
            {


                //verify user login
                String SQLQuery = "SELECT * FROM userLogin WHERE Username = @username AND Userpass = @userpass";
                SqlCommand cmd = new SqlCommand(SQLQuery, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Userpass", userpass);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt_user = new DataTable();
                sda.Fill(dt_user);

                if (dt_user.Rows.Count > 0)
                {
                    //successful login, insert into activity log
                    string loginAct = "logged in.";

                    string sqlQuery_login = @"
                    INSERT INTO actLog (activity, act_ts, act_user)
                    VALUES (@activity, @act_ts, @act_user)";


                    using (SqlCommand cmdLogin = new SqlCommand(sqlQuery_login, conn))
                    {
                        cmdLogin.Parameters.AddWithValue("@activity", loginAct);
                        cmdLogin.Parameters.AddWithValue("@act_ts", DateTime.Now);
                        cmdLogin.Parameters.AddWithValue("@act_user", username);

                        //open connection if it's not already open
                        if (conn.State != ConnectionState.Open)
                        {
                            conn.Open();
                        }

                        //execute the insert command
                        cmdLogin.ExecuteNonQuery();
                    }

                    //show the dashboard and hide the current form
                    Dashboard dashboard = new Dashboard();
                    dashboard.SetUsername(username);
                    dashboard.Show();
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("Invalid username or password. Please ensure to input correct username and password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_userpass.Clear();
                    txt_userpass.Focus();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //ensure the connection is closed
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'courseDescriptionDataSet.userLogin' table. You can move, or remove it, as needed.
            //this.userLoginTableAdapter.Fill(this.courseDescriptionDataSet.userLogin);

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txt_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_userpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
} //end of class
