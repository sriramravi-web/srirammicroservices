using Catalog.Entities;
using MongoDB.Driver;

namespace Catalog.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly IMongoCollection<ProductBrand> _brandsCollection;

        public BrandRepository(IConfiguration config)
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var db = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);

            // support both keys if configuration uses singular or plural name
            var brandsCollectionName = config["DatabaseSettings:BrandsCollectionName"]
                                       ?? config["DatabaseSettings:BrandCollectionName"];

            if (string.IsNullOrEmpty(brandsCollectionName))
            {
                throw new ArgumentException("Missing configuration value for DatabaseSettings:BrandsCollectionName or DatabaseSettings:BrandCollectionName");
            }

            _brandsCollection = db.GetCollection<ProductBrand>(brandsCollectionName);
        }
        public async Task<IEnumerable<ProductBrand>> GetAllProductBrandsAsync()
        {
            return await _brandsCollection.Find(_ => true).ToListAsync();
        }

        public async Task<ProductBrand> GetProductBrandByIdAsync(string id)
        {
            return await _brandsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }
    }
}
