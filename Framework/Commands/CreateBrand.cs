using Domain.Commands;
using Domain.Models;
using Framework.Extensions;
using Repository.Interfaces;
using System.Threading.Tasks;

namespace Framework.Commands;

public class CreateBrand : ICreateBrand
{
    private readonly IRepository _repository;

    public CreateBrand(IRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(BrandModel brand)
    {
        await _repository.SaveDataAsync("CreateBrand", brand.ToCreateBrandDynamicParameters());
    }
}
