using Catalog.Entities;

namespace Catalog.Repositories
{
    public interface IProductTypeRepository
    {
        Task<IEnumerable<ProductType>> GetAllProductTypesAsync();
        Task<ProductType> GetProductTypeByIdAsync(string id);
    }
}
