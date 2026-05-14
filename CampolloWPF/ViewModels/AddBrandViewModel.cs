using CampolloWPF.Commands;
using Domain.Commands;
using Domain.Models;
using Domain.Queries;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CampolloWPF.ViewModels;

public class AddBrandViewModel : BaseViewModel
{
    private readonly ICreateBrand _createBrand;
    private readonly IUpdateBrand _updateBrand;
    private readonly IDeleteBrand _deleteBrand;
    private readonly IGetAllBrands _getAllBrands;

    private int _brandId;
    private string _brandName;
    private string _category;
    private string _country;
    private int _yearEstablished;
    private bool _isEditMode;
    private string _searchText;
    private ObservableCollection<BrandModel> _brands;
    private ObservableCollection<BrandModel> _filteredBrands;

    public AddBrandViewModel(
        ICreateBrand createBrand,
        IUpdateBrand updateBrand,
        IDeleteBrand deleteBrand,
        IGetAllBrands getAllBrands)
    {
        _createBrand = createBrand;
        _updateBrand = updateBrand;
        _deleteBrand = deleteBrand;
        _getAllBrands = getAllBrands;

        Brands = new ObservableCollection<BrandModel>();
        FilteredBrands = new ObservableCollection<BrandModel>();

        AddBrandCommand = new AddBrandCommand(this);
        UpdateBrandCommand = new UpdateBrandCommand(this);
        DeleteBrandCommand = new DeleteBrandCommand(this);
        EditBrandCommand = new EditBrandCommand(this);

        LoadBrandsAsync();
    }

    public int BrandId
    {
        get => _brandId;
        set { _brandId = value; OnPropertyChanged(); }
    }

    public string BrandName
    {
        get => _brandName;
        set { _brandName = value; OnPropertyChanged(); }
    }

    public string Category
    {
        get => _category;
        set { _category = value; OnPropertyChanged(); }
    }

    public string Country
    {
        get => _country;
        set { _country = value; OnPropertyChanged(); }
    }

    public int YearEstablished
    {
        get => _yearEstablished;
        set { _yearEstablished = value; OnPropertyChanged(); }
    }

    public bool IsEditMode
    {
        get => _isEditMode;
        set { _isEditMode = value; OnPropertyChanged(); }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            FilterBrands();
        }
    }

    public ObservableCollection<BrandModel> Brands
    {
        get => _brands;
        set { _brands = value; OnPropertyChanged(); }
    }

    public ObservableCollection<BrandModel> FilteredBrands
    {
        get => _filteredBrands;
        set { _filteredBrands = value; OnPropertyChanged(); }
    }

    public ICommand AddBrandCommand { get; }
    public ICommand UpdateBrandCommand { get; }
    public ICommand DeleteBrandCommand { get; }
    public ICommand EditBrandCommand { get; }

    public async void LoadBrandsAsync()
    {
        try
        {
            var brands = await _getAllBrands.ExecuteAsync();
            Brands.Clear();
            FilteredBrands.Clear();
            foreach (var brand in brands)
            {
                Brands.Add(brand);
                FilteredBrands.Add(brand);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading brands: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public async System.Threading.Tasks.Task AddBrandAsync()
    {
        try
        {
            var brand = new BrandModel
            {
                BrandName = BrandName,
                Category = Category,
                Country = Country,
                YearEstablished = YearEstablished
            };

            await _createBrand.ExecuteAsync(brand);
            ClearForm();
            LoadBrandsAsync();
            MessageBox.Show("Brand added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding brand: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public async System.Threading.Tasks.Task UpdateBrandAsync()
    {
        try
        {
            var brand = new BrandModel
            {
                BrandId = BrandId,
                BrandName = BrandName,
                Category = Category,
                Country = Country,
                YearEstablished = YearEstablished
            };

            await _updateBrand.ExecuteAsync(brand);
            ClearForm();
            LoadBrandsAsync();
            IsEditMode = false;
            MessageBox.Show("Brand updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating brand: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public async System.Threading.Tasks.Task DeleteBrandAsync(int brandId)
    {
        try
        {
            await _deleteBrand.ExecuteAsync(brandId);
            LoadBrandsAsync();
            MessageBox.Show("Brand deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error deleting brand: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public void EditBrand(BrandModel brand)
    {
        BrandId = brand.BrandId;
        BrandName = brand.BrandName;
        Category = brand.Category;
        Country = brand.Country;
        YearEstablished = brand.YearEstablished;
        IsEditMode = true;
    }

    private void ClearForm()
    {
        BrandId = 0;
        BrandName = string.Empty;
        Category = string.Empty;
        Country = string.Empty;
        YearEstablished = 0;
        IsEditMode = false;
    }

    private void FilterBrands()
    {
        FilteredBrands.Clear();
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            foreach (var brand in Brands)
            {
                FilteredBrands.Add(brand);
            }
        }
        else
        {
            var filtered = Brands.Where(b =>
                b.BrandName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                b.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                b.Country.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var brand in filtered)
            {
                FilteredBrands.Add(brand);
            }
        }
    }
}
