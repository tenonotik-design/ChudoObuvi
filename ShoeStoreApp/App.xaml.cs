using ChudoObuvi;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ChudoObuvi
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Отключаем автоматическое завершение при закрытии окна входа
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            LoginWindow loginWindow = new LoginWindow();
            bool? result = loginWindow.ShowDialog();

            if (result == true)
            {
                // Возвращаем нормальный режим завершения
                ShutdownMode = ShutdownMode.OnLastWindowClose;

                MainWindow mainWindow = new MainWindow();
                MainWindow = mainWindow; // Явно назначаем главное окно
                mainWindow.Show();
            }
            else
            {
                Shutdown();
            }
        }
    }

}
