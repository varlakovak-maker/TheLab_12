using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Data;
using PhoneBook.Services;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // Регистрация DbContext для работы с БД
            services.AddDbContext<PhoneBookContext>(options =>
                options.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=PhoneBookDB_Varlakov_2307e1;Trusted_Connection=True;TrustServerCertificate=True;"));

            // Регистрация сервисов
            services.AddSingleton<IDialogService, DialogService>();
            services.AddTransient<MainViewModel>();

            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                window.DataContext = sp.GetRequiredService<MainViewModel>();
                return window;
            });

            var serviceProvider = services.BuildServiceProvider();
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}