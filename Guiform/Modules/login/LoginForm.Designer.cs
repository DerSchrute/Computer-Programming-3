
namespace Guiform.Modules.Login
{
    partial class LoginForm
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Label lblUser;
        private Label lblPass;
        private CheckBox chkShowPass;

        private void InitializeComponent()
        {
            txtPass = new TextBox();
            txtUser = new TextBox();
            btnLogin = new Button();
            lblUser = new Label();
            lblPass = new Label();
            chkShowPass = new CheckBox();



            lblUser.Text = "Username:";
            lblUser.Location = new Point(20, 20);
            lblUser.Size = new Size(60, 20);


            txtUser.Location = new Point(20, 40);
            txtUser.Size = new Size(150, 20);


            lblPass.Text = "Password:";
            lblPass.Location = new Point(20, 75);


            chkShowPass.Text = "Show Password";
            chkShowPass.Location = new Point(180, 95);
            chkShowPass.CheckedChanged += (s, e) =>
            {
                txtPass.PasswordChar = chkShowPass.Checked ? '\0' : '*';
            };


            txtPass.Location = new Point(20, 95);
            txtPass.Size = new Size(150, 40);
            txtPass.PasswordChar = '*';

            btnLogin.Text = "Login";
            btnLogin.Location = new Point(115, 130);
            btnLogin.Size = new Size(75, 25);
            btnLogin.Click += startLogin;


            this.ClientSize = new Size(300, 160);

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            this.Text = "Login Form";
            this.Controls.Add(txtUser);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(chkShowPass);
         






        }
    }
}