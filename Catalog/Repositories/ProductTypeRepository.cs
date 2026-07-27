using Catalog.Entities;
using MongoDB.Driver;

namespace Catalog.Repositories
{
    public class ProductTypeRepository : IProductTypeRepository
    {
        private readonly IMongoCollection<ProductType> _typesCollection;
        public ProductTypeRepository(IConfiguration config)
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var db = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);
            _typesCollection = db.GetCollection<ProductType>(config["DatabaseSettings:TypeCollectionName"]);
        }
        public async Task<IEnumerable<ProductType>> GetAllProductTypesAsync()
        {
            return await _typesCollection.Find(_ => true).ToListAsync();
        }

        public async Task<ProductType> GetProductTypeByIdAsync(string id)
        {
            return await _typesCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }
    }
}
