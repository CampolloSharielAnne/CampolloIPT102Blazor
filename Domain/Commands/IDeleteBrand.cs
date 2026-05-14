using System.Threading.Tasks;

namespace Domain.Commands;

public interface IDeleteBrand
{
    Task ExecuteAsync(int brandId);
}
