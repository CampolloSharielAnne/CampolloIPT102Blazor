using CampolloWPF.Commands;
using CampolloWPF.Services;
using System.Windows.Input;

namespace CampolloWPF.ViewModels;

public class HomeViewModel : BaseViewModel
{
    public ICommand OpenBrandManagementCommand { get; }

    public HomeViewModel(INavigationService navigationService)
    {
        OpenBrandManagementCommand = new OpenBrandManagementCommand(navigationService);
    }
}
