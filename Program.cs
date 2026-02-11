using Personal_Finance_Tracker.Data;
using Personal_Finance_Tracker.Forms;

namespace Personal_Finance_Tracker
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            DatabaseHelper.InitializeDatabase();
            
            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Form1(loginForm.LoggedInUser));
            }
        }
    }
}
