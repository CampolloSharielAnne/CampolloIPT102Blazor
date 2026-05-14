using Domain.Models;
using System.Threading.Tasks;

namespace Domain.Commands;

public interface IUpdateBrand
{
    Task ExecuteAsync(BrandModel brand);
}
