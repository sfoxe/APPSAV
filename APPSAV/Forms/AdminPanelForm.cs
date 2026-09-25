using System;
using System.Linq;
using System.Windows.Forms;
using APPSAV.Data;
using APPSAV.Models;

namespace APPSAV.Forms
{
    public class AdminPanelForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnAuth;
        private ListBox lstTickets;
        private ComboBox cmbStatus;
        private Button btnUpdateStatus;

        private ListBox lstUsers;
        private ComboBox cmbRole;
        private ComboBox cmbSpecialization;
        private Button btnUpdateUser;

        private User? adminUser;

        public AdminPanelForm()
        {
            Text = "Panneau administrateur";
            Width = 800;
            Height = 600;

            Label lEmail = new Label { Text = "Admin email:", Left = 10, Top = 20 };
            txtEmail = new TextBox { Left = 110, Top = 20, Width = 240 };
            Label lPwd = new Label { Text = "Mot de passe:", Left = 380, Top = 20 };
            txtPassword = new TextBox { Left = 480, Top = 20, Width = 120, UseSystemPasswordChar = true };
            btnAuth = new Button { Text = "S'authentifier", Left = 610, Top = 18 };
            btnAuth.Click += BtnAuth_Click;

            lstTickets = new ListBox { Left = 10, Top = 60, Width = 760, Height = 440 };

            cmbStatus = new ComboBox { Left = 10, Top = 520, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Ouvert", "En cours", "Clos", "Annulé" });
            cmbStatus.SelectedIndex = 0;
            btnUpdateStatus = new Button { Left = 220, Top = 520, Width = 120, Text = "Mettre à jour" };
            btnUpdateStatus.Click += BtnUpdateStatus_Click;

            // Users management controls
            lstUsers = new ListBox { Left = 10, Top = 60, Width = 300, Height = 440 };
            lstUsers.SelectedIndexChanged += LstUsers_SelectedIndexChanged;
            cmbRole = new ComboBox { Left = 320, Top = 60, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new object[] { "Client (0)", "Admin (1)", "Superadmin (2)" });
            cmbSpecialization = new ComboBox { Left = 320, Top = 100, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSpecialization.Items.AddRange(new[] { "", "Support général", "Remboursement", "Problème de commande" });
            btnUpdateUser = new Button { Left = 320, Top = 140, Width = 120, Text = "Mettre à jour" };
            btnUpdateUser.Click += BtnUpdateUser_Click;

            // Supprimer et recréer un utilisateur (réinitialisation mot de passe)
            var lblPwdReset = new Label { Text = "Nouveau mdp:", Left = 320, Top = 180 };
            var txtRecreatePwd = new TextBox { Left = 400, Top = 176, Width = 140, UseSystemPasswordChar = true };
            var btnRecreateUser = new Button { Left = 550, Top = 174, Width = 120, Text = "Suppr & Recréer" };
            btnRecreateUser.Click += (s, e) => BtnRecreateUser_Click(s, e, txtRecreatePwd);

            Controls.AddRange(new Control[] { lstUsers, cmbRole, cmbSpecialization, btnUpdateUser, lblPwdReset, txtRecreatePwd, btnRecreateUser });

            Controls.AddRange(new Control[] { lEmail, txtEmail, lPwd, txtPassword, btnAuth, lstTickets, cmbStatus, btnUpdateStatus });
        }

        private void BtnAuth_Click(object? sender, EventArgs e)
        {
            var user = Database.AuthenticateUser(txtEmail.Text.Trim(), txtPassword.Text);
            if (user == null || user.Role < 1)
            {
                MessageBox.Show("Accès admin refusé.");
                return;
            }
            adminUser = user;
            LoadAllTickets();
            LoadAllUsers();
        }

        private void LoadAllUsers()
        {
            lstUsers.Items.Clear();
            var users = Database.GetAllUsers();
            foreach (var u in users) lstUsers.Items.Add(u);
            lstUsers.DisplayMember = "Email";
        }

        private void LstUsers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstUsers.SelectedItem is User u)
            {
                cmbRole.SelectedIndex = u.Role;
                cmbSpecialization.SelectedItem = string.IsNullOrEmpty(u.Specialization) ? "" : u.Specialization;
            }
        }

        private void BtnUpdateUser_Click(object? sender, EventArgs e)
        {
            if (lstUsers.SelectedItem is User u)
            {
                var newRole = cmbRole.SelectedIndex; // 0,1,2
                var spec = cmbSpecialization.SelectedItem?.ToString();
                Database.UpdateUserRoleAndSpec(u.Id, newRole, spec);
                MessageBox.Show("Utilisateur mis à jour.");
                LoadAllUsers();
            }
            else
            {
                MessageBox.Show("Sélectionnez un utilisateur.");
            }
        }

        private void LoadAllTickets()
        {
            lstTickets.Items.Clear();
            var tickets = Database.GetAllTickets();
            foreach (var t in tickets) lstTickets.Items.Add(t);
            lstTickets.DisplayMember = "Title";
        }

        private void BtnUpdateStatus_Click(object? sender, EventArgs e)
        {
            if (lstTickets.SelectedItem is Ticket t)
            {
                Database.UpdateTicketStatus(t.Id, cmbStatus.SelectedItem?.ToString() ?? "");
                MessageBox.Show("Statut mis à jour.");
                LoadAllTickets();
            }
            else
            {
                MessageBox.Show("Sélectionnez un ticket.");
            }
        }

        private void BtnRecreateUser_Click(object? sender, EventArgs e, TextBox txtPwd)
        {
            if (lstUsers.SelectedItem is User u)
            {
                var pwd = txtPwd.Text ?? string.Empty;
                if (string.IsNullOrWhiteSpace(pwd))
                {
                    MessageBox.Show("Entrez un nouveau mot de passe.");
                    return;
                }
                var confirm = MessageBox.Show($"Confirmer suppression et recréation de l'utilisateur {u.Email}?", "Confirmer", MessageBoxButtons.YesNo);
                if (confirm != DialogResult.Yes) return;

                try
                {
                    Database.DeleteUserByEmail(u.Email ?? string.Empty);
                    var newUser = new User
                    {
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Phone = u.Phone,
                        Address = u.Address,
                        Role = u.Role,
                        Specialization = u.Specialization
                    };
                    Database.CreateUser(newUser, pwd);
                    MessageBox.Show("Utilisateur recréé avec succès.");
                    LoadAllUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Sélectionnez un utilisateur.");
            }
        }
    }
}
