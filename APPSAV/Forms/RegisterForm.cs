using System;
using System.Windows.Forms;
using APPSAV.Models;
using APPSAV.Data;

namespace APPSAV.Forms
{
    public class RegisterForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtFirst;
        private TextBox txtLast;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Button btnRegister;

        public RegisterForm()
        {
            Text = "Inscription";
            Width = 400;
            Height = 320;

            Label lbl = new Label { Text = "Email:", Left = 10, Top = 20 };
            txtEmail = new TextBox { Left = 120, Top = 20, Width = 240 };

            Label lblP = new Label { Text = "Mot de passe:", Left = 10, Top = 60 };
            txtPassword = new TextBox { Left = 120, Top = 60, Width = 240, UseSystemPasswordChar = true };

            Label lblF = new Label { Text = "Prénom:", Left = 10, Top = 100 };
            txtFirst = new TextBox { Left = 120, Top = 100, Width = 240 };

            Label lblL = new Label { Text = "Nom:", Left = 10, Top = 140 };
            txtLast = new TextBox { Left = 120, Top = 140, Width = 240 };

            Label lblPhone = new Label { Text = "Téléphone:", Left = 10, Top = 180 };
            txtPhone = new TextBox { Left = 120, Top = 180, Width = 240 };

            Label lblAddr = new Label { Text = "Adresse:", Left = 10, Top = 220 };
            txtAddress = new TextBox { Left = 120, Top = 220, Width = 240 };

            btnRegister = new Button { Text = "S'inscrire", Left = 120, Top = 250, Width = 100 };
            btnRegister.Click += BtnRegister_Click;

            Controls.AddRange(new Control[] { lbl, txtEmail, lblP, txtPassword, lblF, txtFirst, lblL, txtLast, lblPhone, txtPhone, lblAddr, txtAddress, btnRegister });
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Email et mot de passe requis.");
                return;
            }

            var existing = Database.GetUserByEmail(txtEmail.Text.Trim());
            if (existing != null)
            {
                MessageBox.Show("Un compte avec cet email existe déjà.");
                return;
            }

            var user = new User
            {
                Email = txtEmail.Text.Trim(),
                FirstName = txtFirst.Text.Trim(),
                LastName = txtLast.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Role = 0
            };
            Database.CreateUser(user, txtPassword.Text);
            MessageBox.Show("Compte créé.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
