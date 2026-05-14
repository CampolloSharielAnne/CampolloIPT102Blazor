using Dapper;
using Domain.Models;
using Domain.Queries;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Framework.Queries;

public class GetAllBrands : IGetAllBrands
{
    private readonly IRepository _repository;

    public GetAllBrands(IRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BrandModel>> ExecuteAsync()
    {
        return await _repository.GetDataAsync<BrandModel>("GetAllBrands", new DynamicParameters());
    }
}
