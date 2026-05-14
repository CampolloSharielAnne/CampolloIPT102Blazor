using CampolloWPF.ViewModels;
using System;
using System.Windows.Input;

namespace CampolloWPF.Commands;

public class AddBrandCommand : ICommand
{
    private readonly AddBrandViewModel _viewModel;

    public AddBrandCommand(AddBrandViewModel viewModel)
    {
        _viewModel = viewModel;
    }

    public event EventHandler CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }

    public bool CanExecute(object parameter) => true;

    public async void Execute(object parameter)
    {
        await _viewModel.AddBrandAsync();
    }
}
