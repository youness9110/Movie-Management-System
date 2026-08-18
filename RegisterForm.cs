using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp393
{
    public partial class RegisterForm : Form
    {
        private string connectionString = @"Data Source=(localdb)\ProjectModels;Initial Catalog=MoviesDB;Integrated Security=True;";

        public RegisterForm()
        {
            InitializeComponent();
        }

        public RegisterForm(string connectionString) : this()
        {
            this.connectionString = connectionString;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string country = cmbCountry.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(country))
            {
                MessageBox.Show("يرجى إدخال جميع البيانات المطلوبة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO Users (Email, Username, Password, Country) VALUES (@Email, @Username, @Password, @Country)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Country", country);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Done", "100%", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "xx", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtEmail.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbCountry.SelectedIndex = -1;
        }

        private void txt_reg_email_TextChanged(object sender, EventArgs e)
        {

        }
    }
}