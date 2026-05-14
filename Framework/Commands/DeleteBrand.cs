using Domain.Commands;
using Framework.Extensions;
using Repository.Interfaces;
using System.Threading.Tasks;

namespace Framework.Commands;

public class DeleteBrand : IDeleteBrand
{
    private readonly IRepository _repository;

    public DeleteBrand(IRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(int brandId)
    {
        await _repository.SaveDataAsync("DeleteBrand", BrandExtension.ToDeleteBrandDynamicParameters(brandId));
    }
}
