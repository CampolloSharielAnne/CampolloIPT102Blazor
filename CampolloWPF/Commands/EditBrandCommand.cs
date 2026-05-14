using CampolloWPF.ViewModels;
using Domain.Models;
using System;
using System.Windows.Input;

namespace CampolloWPF.Commands;

public class EditBrandCommand : ICommand
{
    private readonly AddBrandViewModel _viewModel;

    public EditBrandCommand(AddBrandViewModel viewModel)
    {
        _viewModel = viewModel;
    }

    public event EventHandler CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }

    public bool CanExecute(object parameter) => parameter is BrandModel;

    public void Execute(object parameter)
    {
        if (parameter is BrandModel brand)
        {
            _viewModel.EditBrand(brand);
        }
    }
}
