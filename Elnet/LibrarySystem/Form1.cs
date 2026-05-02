namespace LibrarySystem
{
    public partial class frmlogin : Form
    {
        private const string DEFAULT_USERNAME = "admin";
        private const string DEFAULT_PASSWORD = "admin123";

        public frmlogin()
        {
            InitializeComponent();
        }

        private void frmlogin_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
            textPassword.UseSystemPasswordChar = true;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textPassword_TextChanged(object sender, EventArgs e) { }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = textPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Empty Fields",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show(
                    "Please enter your username.",
                    "Empty Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Empty Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textPassword.Focus();
                return;
            }

            if (username == DEFAULT_USERNAME && password == DEFAULT_PASSWORD)
            {
                MessageBox.Show(
                    "Login successful! Welcome, " + username + "!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Open Form2 and close the login form
                Form2 mainForm = new Form2();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Invalid username or password. Please try again.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                textPassword.Clear();
                textPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}