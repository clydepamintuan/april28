using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class MainForm : Form

    {
        int selectedID = 0;
        string userRole;

        public MainForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            int selectedID = 0;

            string userRole;
        }

        public MainForm(string role)
        {
            InitializeComponent();

            userRole = role;

            if (userRole == "User")
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }

            LoadBooks();
        }

        public void LoadBooks()
        {
            MySqlConnection con = DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM books";

            MySqlDataAdapter da = new MySqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvBooks.DataSource = dt;

            con.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MySqlConnection con = DBConnection.GetConnection();

            con.Open();

            string query = "INSERT INTO books(title,author,category) VALUES(@title,@author,@category)";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@title", txtTitle.Text);
            cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@category", txtCategory.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Book Added");

            con.Close();

            LoadBooks();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedID = Convert.ToInt32(dgvBooks.Rows[e.RowIndex].Cells[0].Value);

            txtTitle.Text = dgvBooks.Rows[e.RowIndex].Cells[1].Value.ToString();

            txtAuthor.Text = dgvBooks.Rows[e.RowIndex].Cells[2].Value.ToString();

            txtCategory.Text = dgvBooks.Rows[e.RowIndex].Cells[3].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MySqlConnection con = DBConnection.GetConnection();

            con.Open();

            string query = "UPDATE books SET title=@title, author=@author, category=@category WHERE id=@id";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@title", txtTitle.Text);
            cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@category", txtCategory.Text);
            cmd.Parameters.AddWithValue("@id", selectedID);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Book Updated");

            con.Close();

            LoadBooks();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            MySqlConnection con = DBConnection.GetConnection();

            con.Open();

            string query = "DELETE FROM books WHERE id=@id";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", selectedID);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Book Deleted");

            con.Close();

            LoadBooks();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            MySqlConnection con = DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM books WHERE title LIKE @search OR author LIKE @search OR category LIKE @search";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvBooks.DataSource = dt;

            con.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to logout?",
        "Logout",
        MessageBoxButtons.YesNo
    );

            if (result == DialogResult.Yes)
            {
                Login login = new Login();

                login.Show();

                this.Hide();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            MySqlConnection con = DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM books WHERE title LIKE @search OR author LIKE @search OR category LIKE @search";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

            MySqlDataAdapter da = new MySqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvBooks.DataSource = dt;

            con.Close();
        }
    }
}

