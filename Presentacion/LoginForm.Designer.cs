namespace Presentacion
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();

            // lblUsername
            lblUsername.Text = "Usuario";
            lblUsername.Location = new Point(30, 30);

            // txtUsername
            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(120, 30);
            txtUsername.Size = new Size(150, 23);

            // lblPassword
            lblPassword.Text = "Contraseña";
            lblPassword.Location = new Point(30, 80);

            // txtPassword
            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(120, 80);
            txtPassword.Size = new Size(150, 23);
            txtPassword.PasswordChar = '*';

            // btnLogin
            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Login";
            btnLogin.Location = new Point(120, 130);
            btnLogin.Size = new Size(100, 30);
            btnLogin.Click += btnLogin_Click;

            // LoginForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 220);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Name = "LoginForm";
            Text = "Sistema de Autobuses - Login";
        }
    }
}