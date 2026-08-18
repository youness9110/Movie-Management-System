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

namespace WindowsFormsApp393
{


    public partial class HomeForm : Form
    {
        private DataTable dataTable = new DataTable();
        public HomeForm()
        {
            InitializeComponent();
        }
        private string DBconnection = "Data Source=AHMEDHOSSAM\\SQLEXPRESS;Initial Catalog=Login_teest;Integrated Security=True;";

        private void buttonShowMovies_Click(object sender, EventArgs e)
        {
            string category = comboBoxCategory.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(category))
            {
                if (category == "All Movies")
                {
                    ShowAllMovies();
                }
                else
                {
                    RankMoviesByCategory(category);
                }
            }
            else
            {
                MessageBox.Show("Please select a category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAllMovies()
        {
            using (SqlConnection connection = new SqlConnection(DBconnection))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM [dbo].[Movies]";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        dataTable.Clear();
                        adapter.Fill(dataTable);
                        dataGridViewMovies.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RankMoviesByCategory(string category)
        {
            using (SqlConnection connection = new SqlConnection(DBconnection))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM [dbo].[Movies] WHERE Category = @Category";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Category", category);
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        dataTable.Clear();
                        adapter.Fill(dataTable);
                        dataGridViewMovies.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            DataView dvMovies = dataTable.DefaultView;
            dvMovies.RowFilter = "Title Like '%" + txt_search.Text + "%'";
        }

        private void button_Move_Click(object sender, EventArgs e)
        {
            string category = comboBoxCategory.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(category))
            {
                if (category == "All Movies")
                {
                    ShowAllMovies();
                }
                if (category == "Comedy")
                {
                    ComedyForm comedyForm = new ComedyForm();
                    comedyForm.Show();
                }
                if (category == "Action")
                {
                    ActionForm actionForm = new ActionForm();
                    actionForm.Show();
                }
                if (category == "Horror")
                {
                    HorrorForm horrorForm = new HorrorForm();
                    horrorForm.Show();
                }
                if (category == "All Movies"){
                    AllMoviesForm allMoviesForm = new AllMoviesForm();
                    allMoviesForm.Show();
                }
            }
            else
            {
                MessageBox.Show("Please select a category.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
