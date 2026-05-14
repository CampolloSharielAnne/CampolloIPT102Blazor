using CampolloWPF.Services;
using CampolloWPF.ViewModels;
using System;
using System.Windows.Input;

namespace CampolloWPF.Commands;

public class OpenBrandManagementCommand : ICommand
{
    private readonly INavigationService _navigationService;

    public OpenBrandManagementCommand(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    public event EventHandler CanExecuteChanged;

    public bool CanExecute(object parameter) => true;

    public void Execute(object parameter)
    {
        _navigationService.Navigate<AddBrandViewModel>();
    }
}
