using CampolloWPF.ViewModels;
using System;
using System.Windows.Input;

namespace CampolloWPF.Commands;

public class DeleteBrandCommand : ICommand
{
    private readonly AddBrandViewModel _viewModel;

    public DeleteBrandCommand(AddBrandViewModel viewModel)
    {
        _viewModel = viewModel;
    }

    public event EventHandler CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }

    public bool CanExecute(object parameter) => parameter != null;

    public async void Execute(object parameter)
    {
        if (parameter is int brandId)
        {
            await _viewModel.DeleteBrandAsync(brandId);
        }
    }
}
