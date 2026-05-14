using CampolloWPF.Stores;
using CampolloWPF.ViewModels;
using System;

namespace CampolloWPF.Services;

public class NavigationService : INavigationService
{
    private readonly NavigationStore _navigationStore;
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(NavigationStore navigationStore, IServiceProvider serviceProvider)
    {
        _navigationStore = navigationStore;
        _serviceProvider = serviceProvider;
    }

    public void Navigate<TViewModel>() where TViewModel : class
    {
        var viewModel = _serviceProvider.GetService(typeof(TViewModel)) as BaseViewModel;
        _navigationStore.CurrentViewModel = viewModel;
    }
}
