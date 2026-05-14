using CampolloWPF.Services;
using CampolloWPF.Stores;
using CampolloWPF.ViewModels;
using CampolloWPF.Views;
using Domain.Commands;
using Domain.Queries;
using Framework.Commands;
using Framework.Queries;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repository.Interfaces;
using System;
using System.IO;
using System.Windows;

namespace CampolloWPF;

public partial class App : Application
{
    private IServiceProvider _serviceProvider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var databaseInitializer = new DatabaseInitializer(connectionString);
        await databaseInitializer.InitializeAsync();

        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection, connectionString);
        _serviceProvider = serviceCollection.BuildServiceProvider();

        var navigationStore = _serviceProvider.GetRequiredService<NavigationStore>();
        var navigationService = _serviceProvider.GetRequiredService<INavigationService>();
        navigationService.Navigate<HomeViewModel>();

        var mainWindow = new MainWindow
        {
            DataContext = _serviceProvider.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();
    }

    private void ConfigureServices(IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IRepository>(provider => new Repository.Repository(connectionString));

        services.AddSingleton<ICreateBrand, CreateBrand>();
        services.AddSingleton<IUpdateBrand, UpdateBrand>();
        services.AddSingleton<IDeleteBrand, DeleteBrand>();
        services.AddSingleton<IGetAllBrands, GetAllBrands>();
        services.AddSingleton<IReadBrandById, ReadBrandById>();

        services.AddSingleton<NavigationStore>();
        services.AddSingleton<INavigationService, NavigationService>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<AddBrandViewModel>();
    }
}
