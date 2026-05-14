using Domain.Models;
using System.Threading.Tasks;

namespace Domain.Commands;

public interface ICreateBrand
{
    Task ExecuteAsync(BrandModel brand);
}
