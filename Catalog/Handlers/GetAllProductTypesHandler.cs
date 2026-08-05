using Catalog.Queries;
using Catalog.Repositories;
using Catalog.Responses;
using MediatR;
using Catalog.Mappers;

namespace Catalog.Handlers
{
    public class GetAllProductTypesHandler : IRequestHandler<GetAllProductTypesQuery, IList<ProductTypeResponse>>
    {
        private readonly IProductTypeRepository _productTypeRepository;

        public GetAllProductTypesHandler(IProductTypeRepository productTypeRepository)
        {
            _productTypeRepository = productTypeRepository;
        }
        public async Task<IList<ProductTypeResponse>> Handle(GetAllProductTypesQuery request, CancellationToken cancellationToken)
        {
            var productTypeList = await _productTypeRepository.GetAllProductTypesAsync();
            return productTypeList.ToResponseList();
        }
    }
}
