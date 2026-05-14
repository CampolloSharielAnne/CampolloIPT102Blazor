using Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Queries;

public interface IGetAllBrands
{
    Task<IEnumerable<BrandModel>> ExecuteAsync();
}
