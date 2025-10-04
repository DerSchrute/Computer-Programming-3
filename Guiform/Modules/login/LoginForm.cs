using System.Windows.Forms;
namespace Guiform.Modules.Login
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void startLogin(object sender, EventArgs args)
        {
            string username = txtUser.Text;
            string password = txtPass.Text;
            bool isValidAccount = username == "Niggersaurus" && password == "42069";


            if (isValidAccount)
            {
                MessageBox.Show("Allahu Akbar!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Proceed to the next part of the application
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            /**
            // Simple validation logic (for demonstration purposes)
            if (username == "admin" && password == "password")
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Proceed to the next part of the application
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            **/

            
        }
    }
}