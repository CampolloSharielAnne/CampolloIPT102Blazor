using Domain.Models;
using System.Threading.Tasks;

namespace Domain.Queries;

public interface IReadBrandById
{
    Task<BrandModel> ExecuteAsync(int brandId);
}
