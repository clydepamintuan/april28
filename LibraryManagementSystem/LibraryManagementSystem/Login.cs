using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;


namespace LibraryManagementSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            MySqlConnection con = DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM users WHERE username=@user AND password=@pass";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@user", txtUsername.Text);
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

            MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string role = reader["role"].ToString();

                MessageBox.Show("Login Successful");

                MainForm main = new MainForm(role);

                main.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Account");
            }

            con.Close();
        }
    }
}