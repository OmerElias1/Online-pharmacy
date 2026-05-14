using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OnlinePharmacy
{
    public partial class MainPage2 : Form
    {
        private string currentUsername;
        string conStr = "Data Source=DESKTOP-7QA2AHH\\MSSQLSERVER03;Initial Catalog=pharmacy;Integrated Security=True;Encrypt=False";

        public MainPage2(string username)
        {
            InitializeComponent();

            currentUsername = username;

            // Do NOT call userControl41.SetUsername(currentUsername) here

            SidePanel.Height = button1.Height;
            SidePanel.Top = button1.Top;
            userControl11.BringToFront();

            userControl11.AddToCart += HandleAddToCart;
            userControl21.AddToCart += HandleAddToCart;

            userControl31.SetMainForm(this);
        }

        public string CurrentUsername => currentUsername;

        public UserControl4 UserControl41 => userControl41;

        private void HandleAddToCart(string medicineName, decimal price)
        {
            userControl31.AddItemToCart(medicineName, price);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button1.Height;
            SidePanel.Top = button1.Top;
            userControl11.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button2.Height;
            SidePanel.Top = button2.Top;
            userControl21.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button3.Height;
            SidePanel.Top = button3.Top;
            userControl31.BringToFront();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SidePanel.Height = button4.Height;
            SidePanel.Top = button4.Top;
            userControl41.SetUsername(currentUsername); // Set username and load order history here
            userControl41.BringToFront();
            // userControl41.RefreshOrderHistory(); // Not needed if SetUsername loads order history
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string keyword = searchTextBox.Text.Trim();

            UserControl2 control2 = new UserControl2();

            SidePanel.Height = button2.Height;
            SidePanel.Top = button2.Top;
            userControl21.BringToFront();

            control2.SearchMedicine(keyword);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                try
                {
                    string query = "exec deleteUser @usrename";
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("exec deleteUser @username", con))
                    {
                        cmd.Parameters.AddWithValue("@username", currentUsername);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Account Deleted Successfully.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loginPageForm Login = new loginPageForm();
                        this.Hide();
                        Login.FormClosed += (s, args) => this.Close();
                        Login.Show();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
