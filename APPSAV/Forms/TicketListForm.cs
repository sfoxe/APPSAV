using System;
using System.Linq;
using System.Windows.Forms;
using APPSAV.Data;
using APPSAV.Models;

namespace APPSAV.Forms
{
    public class TicketListForm : Form
    {
        private TextBox txtEmail;
        private Button btnLoad;
        private ListBox lstTickets;
        private ListBox lstMessages;
        private TextBox txtMessage;
        private Button btnSend;

        private Ticket? selectedTicket;
        private User? currentUser;

        public TicketListForm()
        {
            Text = "Mes tickets";
            Width = 800;
            Height = 600;

            Label lEmail = new Label { Text = "Email client:", Left = 10, Top = 20 };
            txtEmail = new TextBox { Left = 110, Top = 20, Width = 300 };
            btnLoad = new Button { Text = "Charger", Left = 420, Top = 18 };
            btnLoad.Click += BtnLoad_Click;

            lstTickets = new ListBox { Left = 10, Top = 60, Width = 380, Height = 480 };
            lstTickets.DoubleClick += LstTickets_DoubleClick;

            lstMessages = new ListBox { Left = 410, Top = 60, Width = 360, Height = 440 };
            txtMessage = new TextBox { Left = 410, Top = 510, Width = 280 };
            btnSend = new Button { Left = 700, Top = 510, Text = "Envoyer" };
            btnSend.Click += BtnSend_Click;

            Controls.AddRange(new Control[] { lEmail, txtEmail, btnLoad, lstTickets, lstMessages, txtMessage, btnSend });
        }

        private void BtnLoad_Click(object? sender, EventArgs e)
        {
            lstTickets.Items.Clear();
            lstMessages.Items.Clear();
            selectedTicket = null;
            currentUser = Database.GetUserByEmail(txtEmail.Text.Trim());
            if (currentUser == null)
            {
                MessageBox.Show("Aucun utilisateur trouvé pour cet email.");
                return;
            }
            var tickets = Database.GetTicketsForUser(currentUser.Id);
            foreach (var t in tickets) lstTickets.Items.Add(t);
            lstTickets.DisplayMember = "Title";
        }

        private void LstTickets_DoubleClick(object? sender, EventArgs e)
        {
            if (lstTickets.SelectedItem is Ticket t)
            {
                selectedTicket = t;
                LoadMessages();
            }
        }

        private void LoadMessages()
        {
            lstMessages.Items.Clear();
            if (selectedTicket == null) return;
            var msgs = Database.GetMessagesForTicket(selectedTicket.Id);
            foreach (var m in msgs)
            {
                var user = Database.GetUserByEmail("superadmin@local");
                lstMessages.Items.Add($"[{m.DateCreated:o}] ({m.AuthorId}) {m.Content}");
            }
        }

        private void BtnSend_Click(object? sender, EventArgs e)
        {
            if (selectedTicket == null) { MessageBox.Show("Sélectionnez un ticket."); return; }
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;
            if (currentUser == null) { MessageBox.Show("Chargez un utilisateur."); return; }
            Database.AddMessage(selectedTicket.Id, currentUser.Id, txtMessage.Text.Trim());
            txtMessage.Clear();
            LoadMessages();
        }
    }
}
