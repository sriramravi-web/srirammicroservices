using Catalog.Entities;
using Catalog.Responses;

namespace Catalog.Mappers
{
    public static class ProductBrandMapper
    {
        public static ProductBrandResponse ToResponse(this ProductBrand brand)
        {
            return new ProductBrandResponse
            {
                Id = brand.Id,
                Name = brand.Name
            };
        }
        public static IList<ProductBrandResponse> ToResponseList(this IEnumerable<ProductBrand> brands)
        {
            return brands.Select(b => b.ToResponse()).ToList();
        }
    }
}
