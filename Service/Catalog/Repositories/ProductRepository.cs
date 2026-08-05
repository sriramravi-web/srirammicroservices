using Catalog.Entities;
using Catalog.Specifications;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Catalog.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _productsCollection;
        private readonly IMongoCollection<ProductBrand> _productBrandsCollection;
        private readonly IMongoCollection<ProductType> _productTypesCollection;
        public ProductRepository(IConfiguration config) 
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var db = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);
            _productsCollection = db.GetCollection<Product>(config["DatabaseSettings:ProductsCollectionName"]);
            _productBrandsCollection = db.GetCollection<ProductBrand>(config["DatabaseSettings:BrandCollectionName"]);
            _productTypesCollection = db.GetCollection<ProductType>(config["DatabaseSettings:TypeCollectionName"]);
        }
        public async Task<Product> CreateProduct(Product product)
        {
            await _productsCollection.InsertOneAsync(product);
            return product;
        }

        public async Task<bool> DeleteProduct(string productId)
        {
            var deletedProduct = await _productsCollection.DeleteOneAsync(p => p.Id == productId);
            return deletedProduct.IsAcknowledged && deletedProduct.DeletedCount > 0;
        }

        public async Task<ProductBrand> GetProductBrandByIdAsync(string productBrandId)
        {
            return await _productBrandsCollection.Find(b => b.Id == productBrandId).FirstOrDefaultAsync();
        }

        public Task<Product> GetProductByIdAsync(string productId)
        {
            return _productsCollection.Find(p => p.Id == productId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByBrandAsync(string name)
        {
            return await _productsCollection.Find(p => p.Brand.Name.ToLower() == name.ToLower()).ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
        {
            var filter = Builders<Product>.Filter
                .Regex(p => p.Name, new BsonRegularExpression($".*{name}.*", "i"));
            return await _productsCollection.Find(filter).ToListAsync();
        }

        public async Task<ProductType> GetProductTypeByIdAsync(string productTypeId)
        {
            return await _productTypesCollection.Find(t => t.Id == productTypeId).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateProduct(Product product)
        {
            var updatedProduct = await _productsCollection.ReplaceOneAsync(p => p.Id == product.Id, product);
            return updatedProduct.IsAcknowledged && updatedProduct.ModifiedCount > 0;
        }
        public async Task<Pagination<Product>> GetProductsAsync(CatalogSpecParams catalogSpecParams)
        {
            var builder = Builders<Product>.Filter;
            var filter = builder.Empty;
            if (!string.IsNullOrEmpty(catalogSpecParams.Search))
            {
                filter &= builder.Where(p => p.Name.ToLower().Contains(catalogSpecParams.Search.ToLower()));
            }
            if(!string.IsNullOrEmpty(catalogSpecParams.ProductBrandId))
            {
                filter &= builder.Eq(p => p.Brand.Id, catalogSpecParams.ProductBrandId);
            }
            if(!string.IsNullOrEmpty(catalogSpecParams.ProductTypeId))
            {
                filter &= builder.Eq(p => p.Type.Id, catalogSpecParams.ProductTypeId);
            }

            var totalItems = await _productsCollection.CountDocumentsAsync(filter);
            var data = await ApplyDataFilter(catalogSpecParams, filter);

            return new Pagination<Product>(catalogSpecParams.PageIndex, catalogSpecParams.PageSize, (int)totalItems, data);
        }

        private async Task<IReadOnlyCollection<Product>> ApplyDataFilter(CatalogSpecParams catalogSpecParams, FilterDefinition<Product> filter)
        {
            var sortDefinition = Builders<Product>.Sort.Ascending("Name");
            if (!string.IsNullOrEmpty(catalogSpecParams.Sort))
            {
                sortDefinition = catalogSpecParams.Sort.ToLower() switch
                {
                    "priceAsc" => Builders<Product>.Sort.Ascending(p => p.Price),
                    "priceDesc" => Builders<Product>.Sort.Descending(p => p.Price),
                    _ => Builders<Product>.Sort.Ascending(p => p.Name)
                };
            }

            return await _productsCollection.Find(filter)
                .Sort(sortDefinition)
                .Skip((catalogSpecParams.PageIndex - 1) * catalogSpecParams.PageSize)
                .Limit(catalogSpecParams.PageSize)
                .ToListAsync();
        }
    }
}
