using Catalog.Responses;
using MediatR;

namespace Catalog.Commands
{
    public record CreateProductCommand: IRequest<ProductResponse>
    {
        public string Name { get; init; }
        public string Summary { get; init; }
        public string Description { get; init; }
        public string ImageFile { get; init; }
        public string ProductBrandId { get; init; }
        public string ProductTypeId { get; init; }
        public decimal Price { get; init; }
    }
}
