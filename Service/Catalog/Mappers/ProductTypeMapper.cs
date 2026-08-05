using Catalog.Entities;
using Catalog.Responses;

namespace Catalog.Mappers
{
    public static class ProductTypeMapper
    {
        public static ProductTypeResponse ToResponse(this ProductType type)
        {
            return new ProductTypeResponse
            {
                Id = type.Id,
                Name = type.Name
            };
        }
        public static IList<ProductTypeResponse> ToResponseList(this IEnumerable<ProductType> types)
        {
            return types.Select(t => t.ToResponse()).ToList();
        }
    }
}
