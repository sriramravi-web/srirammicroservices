using Catalog.Commands;
using Catalog.Mappers;
using Catalog.Repositories;
using Catalog.Responses;
using MediatR;

namespace Catalog.Handlers
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductResponse>
    {
        private readonly IProductRepository _productRepository;

        public CreateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            // Fetch Brand and Type from the repository
            var brand = await _productRepository.GetProductBrandByIdAsync(request.ProductBrandId);
            var type = await _productRepository.GetProductTypeByIdAsync(request.ProductTypeId);

            if(brand == null || type == null)
            {
                throw new ApplicationException("Invalid Product Brand or Type is specified");
            }

            // Match to entity
            var productEntity = request.ToEntity(brand, type);
            var newProduct = await _productRepository.CreateProduct(productEntity);
            return newProduct.ToResponse();
        }
    }
}
