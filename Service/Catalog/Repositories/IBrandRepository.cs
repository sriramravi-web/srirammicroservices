using Catalog.Entities;

namespace Catalog.Repositories
{
    public interface IBrandRepository
    {
        Task<IEnumerable<ProductBrand>> GetAllProductBrandsAsync();
        Task<ProductBrand> GetProductBrandByIdAsync(string id);
    }
}
