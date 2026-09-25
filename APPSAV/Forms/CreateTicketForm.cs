using System;
using System.Windows.Forms;
using APPSAV.Models;
using APPSAV.Data;

namespace APPSAV.Forms
{
    public class CreateTicketForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtTitle;
        private ComboBox cmbCategory;
        private TextBox txtOrderNumber;
        private TextBox txtAddress;
        private TextBox txtDescription;
        private Button btnCreate;

        public CreateTicketForm()
        {
            Text = "Créer un ticket";
            Width = 480;
            Height = 420;

            Label lEmail = new Label { Text = "Email client:", Left = 10, Top = 20 };
            txtEmail = new TextBox { Left = 140, Top = 20, Width = 300 };

            Label lTitle = new Label { Text = "Titre:", Left = 10, Top = 60 };
            txtTitle = new TextBox { Left = 140, Top = 60, Width = 300 };

            Label lCat = new Label { Text = "Catégorie:", Left = 10, Top = 100 };
            cmbCategory = new ComboBox { Left = 140, Top = 100, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategory.Items.AddRange(new[] { "Support général", "Remboursement", "Problème de commande" });
            cmbCategory.SelectedIndex = 0;

            Label lOrder = new Label { Text = "N° de commande:", Left = 10, Top = 140 };
            txtOrderNumber = new TextBox { Left = 140, Top = 140, Width = 200 };

            Label lAddr = new Label { Text = "Adresse (livraison):", Left = 10, Top = 180 };
            txtAddress = new TextBox { Left = 140, Top = 180, Width = 300 };

            Label lDesc = new Label { Text = "Description du problème:", Left = 10, Top = 220 };
            txtDescription = new TextBox { Left = 140, Top = 220, Width = 300, Height = 100, Multiline = true }; 

            btnCreate = new Button { Text = "Créer", Left = 140, Top = 340, Width = 100 };
            btnCreate.Click += BtnCreate_Click;

            Controls.AddRange(new Control[] { lEmail, txtEmail, lTitle, txtTitle, lCat, cmbCategory, lOrder, txtOrderNumber, lAddr, txtAddress, lDesc, txtDescription, btnCreate });
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Email et titre requis.");
                return;
            }

            var email = txtEmail.Text.Trim();
            var user = Database.GetUserByEmail(email);
            if (user == null)
            {
                // create a simple account without known password
                user = Database.CreateUser(new User { Email = email, FirstName = "", LastName = "", Role = 0 }, Guid.NewGuid().ToString());
            }

            var ticket = new Ticket
            {
                Title = txtTitle.Text.Trim(),
                Category = cmbCategory.SelectedItem?.ToString(),
                Description = txtDescription.Text.Trim(),
                Status = "Ouvert",
                ClientId = user.Id,
                OrderNumber = txtOrderNumber.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };
            Database.CreateTicket(ticket);
            MessageBox.Show("Ticket créé.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
