namespace APPSAV
{
    public partial class Form1 : Form
    {
        private Button btnRegister;
        private Button btnLogin;
        private Button btnCreateTicket;
        private Button btnViewTickets;
        private Button btnAdminPanel;

        public Form1()
        {
            InitializeComponent();

            // initialize database
            Data.Database.Initialize();

            // build simple UI
            btnRegister = new Button { Text = "S'inscrire", Left = 20, Top = 20, Width = 120 };
            btnLogin = new Button { Text = "Se connecter", Left = 160, Top = 20, Width = 120 };
            btnCreateTicket = new Button { Text = "Créer un ticket", Left = 20, Top = 60, Width = 120 };
            btnViewTickets = new Button { Text = "Voir mes tickets", Left = 160, Top = 60, Width = 120 };
            btnAdminPanel = new Button { Text = "Panneau admin", Left = 20, Top = 100, Width = 260 };

            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(btnCreateTicket);
            Controls.Add(btnViewTickets);
            Controls.Add(btnAdminPanel);

            btnRegister.Click += BtnRegister_Click;
            btnLogin.Click += BtnLogin_Click;
            btnCreateTicket.Click += BtnCreateTicket_Click;
            btnViewTickets.Click += BtnViewTickets_Click;
            btnAdminPanel.Click += BtnAdminPanel_Click;
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            using var f = new Forms.RegisterForm();
            f.ShowDialog();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            using var f = new Forms.LoginForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show($"Connecté en tant que {f.AuthenticatedUser?.Email}");
            }
        }

        private void BtnCreateTicket_Click(object? sender, EventArgs e)
        {
            using var f = new Forms.CreateTicketForm();
            f.ShowDialog();
        }

        private void BtnViewTickets_Click(object? sender, EventArgs e)
        {
            using var f = new Forms.TicketListForm();
            f.ShowDialog();
        }

        private void BtnAdminPanel_Click(object? sender, EventArgs e)
        {
            using var f = new Forms.AdminPanelForm();
            f.ShowDialog();
        }
    }
}
