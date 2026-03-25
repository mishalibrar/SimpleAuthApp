using System;
using System.Windows.Forms;

namespace SimpleAuthApp
{
    public partial class HomeForm : Form
    {
        public HomeForm(string username)
        {
            InitializeComponent();
            lblWelcome.Text = $"Welcome, {username}!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SignupForm signup = new SignupForm();
            signup.Show();
            this.Close();
        }
    }
}
