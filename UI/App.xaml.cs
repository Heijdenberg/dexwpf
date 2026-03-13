using Core;
using Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;
using System.Windows;
using ViewModels;

namespace UI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<App>()
                .Build();

            var username = configuration["Dexcom:Username"];
            var password = configuration["Dexcom:Password"];

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Missing Dexcom credentials in User Secrets.");
            }

            var services = new ServiceCollection();

            services.AddSingleton<IGetBloodSugarService>(sp =>
                new GetBloodSugarService(
                    new HttpClient(),
                    username,
                    password));

            services.AddSingleton<MainWindowVM>();
            services.AddSingleton<MainWindow>();

            var provider = services.BuildServiceProvider();

            var window = provider.GetRequiredService<MainWindow>();
            window.DataContext = provider.GetRequiredService<MainWindowVM>();
            window.Show();
        }
    }
}