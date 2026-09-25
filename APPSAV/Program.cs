namespace APPSAV
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            try
            {
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                try
                {
                    var logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error.log");
                    System.IO.File.WriteAllText(logPath, ex.ToString());
                }
                catch { }
                // Show a message box so the user sees the exception immediately
                MessageBox.Show("Une erreur est survenue au démarrage:\n" + ex.Message + "\nVoir error.log dans le dossier de l'application pour plus de détails.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}