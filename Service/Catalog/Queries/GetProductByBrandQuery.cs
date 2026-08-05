using Catalog.Responses;
using MediatR;

namespace Catalog.Queries
{
    public record GetProductByBrandQuery(string Brand): IRequest<IList<ProductResponse>>
    {
    }
}
