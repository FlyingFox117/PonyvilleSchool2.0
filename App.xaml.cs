using PonyvilleSchool2._0.Services;
using PonyvilleSchool2._0.Views;
using System.Configuration;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace PonyvilleSchool2._0
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var result = await TryAutoLogin();
            if (!result)
            {
                var start = new StartWindow();
                start.Show();
            }
            else
            {
                var start = new MainMenuWindow();
                start.Show();
            }
        }

        private async Task<bool> TryAutoLogin()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string folder = Path.Combine(appData, "Ponyville School");
            string tokenPath = Path.Combine(folder, "session.dat");

            if (!File.Exists(tokenPath))
                return false;

            string token = File.ReadAllText(tokenPath);

            bool valid = await AppState.Instance.Supabase.CheckToken(token);

            return valid;
        }
    }

}
