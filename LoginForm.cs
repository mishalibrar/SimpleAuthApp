using System;
using System.Windows.Forms;

namespace SimpleAuthApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Simple validation
            if (string.IsNullOrWhiteSpace(txtUserOrEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your credentials!", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // In a real app, you'd check a database here. 
                // For this beginner version, any input works!
                HomeForm home = new HomeForm(txtUserOrEmail.Text);
                home.Show();
                this.Hide();
            }
        }

        private void lblSignup_Click(object sender, EventArgs e)
        {
            SignupForm signup = new SignupForm();
            signup.Show();
            this.Hide();
        }
    }
}
