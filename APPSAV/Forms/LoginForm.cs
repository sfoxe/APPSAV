using System;
using System.Windows.Forms;
using APPSAV.Models;
using APPSAV.Data;

namespace APPSAV.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;

        public User? AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            Text = "Connexion";
            Width = 360;
            Height = 180;

            Label lbl = new Label { Text = "Email:", Left = 10, Top = 20 };
            txtEmail = new TextBox { Left = 100, Top = 20, Width = 220 };

            Label lblP = new Label { Text = "Mot de passe:", Left = 10, Top = 60 };
            txtPassword = new TextBox { Left = 100, Top = 60, Width = 220, UseSystemPasswordChar = true };

            btnLogin = new Button { Text = "Se connecter", Left = 100, Top = 100, Width = 120 };
            btnLogin.Click += BtnLogin_Click;

            Controls.AddRange(new Control[] { lbl, txtEmail, lblP, txtPassword, btnLogin });
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            var user = Database.AuthenticateUser(txtEmail.Text.Trim(), txtPassword.Text);
            if (user == null)
            {
                MessageBox.Show("Email ou mot de passe invalide.");
                return;
            }
            AuthenticatedUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
