using Dapper;
using Domain.Models;
using Domain.Queries;
using Repository.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace Framework.Queries;

public class ReadBrandById : IReadBrandById
{
    private readonly IRepository _repository;

    public ReadBrandById(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<BrandModel> ExecuteAsync(int brandId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@BrandId", brandId);
        var result = await _repository.GetDataAsync<BrandModel>("ReadBrandById", parameters);
        return result.FirstOrDefault();
    }
}
