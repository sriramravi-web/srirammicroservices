using Catalog.Queries;
using Catalog.Repositories;
using Catalog.Responses;
using MediatR;
using Catalog.Mappers;

namespace Catalog.Handlers
{
    public class GetAllProductBrandsHandler : IRequestHandler<GetAllProductBrandsQuery, IList<ProductBrandResponse>>
    {
        private readonly IBrandRepository _brandRepository;

        public GetAllProductBrandsHandler(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }
        public async Task<IList<ProductBrandResponse>> Handle(GetAllProductBrandsQuery request, CancellationToken cancellationToken)
        {
            var brandList = await _brandRepository.GetAllProductBrandsAsync();
            return brandList.ToResponseList();
        }
    }
}
