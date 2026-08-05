using Catalog.Commands;
using Catalog.Mappers;
using Catalog.Repositories;
using MediatR;

namespace Catalog.Handlers
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(request.Id);
            if (existingProduct == null)
            {
                throw new KeyNotFoundException($"Product with Id {request.Id} not found.");
            }

            // Fetch brand and type
            var brand = await _productRepository.GetProductBrandByIdAsync(request.ProductBrandId);
            var type = await _productRepository.GetProductTypeByIdAsync(request.ProductTypeId);

            if(brand == null || type == null)
            {
                throw new ApplicationException("Invalid Brand or Type is Specified.");
            }

            // Update the product properties, Mapper role
            var updatedProduct = request.ToUpdateEntity(existingProduct, brand, type);

            // Update the product in the repository
            return await _productRepository.UpdateProduct(updatedProduct);
        }
    }
}
