using Catalog.Entities;
using MongoDB.Driver;
using System.Text.Json;

namespace Catalog.Data
{
    public class DatabaseSeeder
    {
        public static async Task SeedAsync(IConfiguration config)
        {
            var client = new MongoClient(config["DatabaseSettings:ConnectionString"]);
            var db = client.GetDatabase(config["DatabaseSettings:DatabaseName"]);
            var _productsCollection = db.GetCollection<Product>(config["DatabaseSettings:ProductsCollectionName"]);
            var _productBrandsCollection = db.GetCollection<ProductBrand>(config["DatabaseSettings:BrandCollectionName"]);
            var _productTypesCollection = db.GetCollection<ProductType>(config["DatabaseSettings:TypeCollectionName"]);

            var SeedBasePath = Path.Combine("Data", "SeedData");

            // Seed Product Brands
            List<ProductBrand> brandList = new();
            if ((await _productBrandsCollection.CountDocumentsAsync(_ => true)) == 0)
            {
                var brandData = await File.ReadAllTextAsync(Path.Combine(SeedBasePath, "brands.json"));
                brandList = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);
                await _productBrandsCollection.InsertManyAsync(brandList);
            }
            else
            {
                brandList = await _productBrandsCollection.Find(_ => true).ToListAsync();
            }

            // Seed Product Types
            List<ProductType> typeList = new();
            if ((await _productTypesCollection.CountDocumentsAsync(_ => true)) == 0)
            {
                var typeData = await File.ReadAllTextAsync(Path.Combine(SeedBasePath, "types.json"));
                typeList = JsonSerializer.Deserialize<List<ProductType>>(typeData);
                await _productTypesCollection.InsertManyAsync(typeList);
            }
            else
            {
                typeList = await _productTypesCollection.Find(_ => true).ToListAsync();
            }

            // Seed Products
            if ((await _productsCollection.CountDocumentsAsync(_ => true)) == 0)
            {
                var productData = await File.ReadAllTextAsync(Path.Combine(SeedBasePath, "products.json"));
                var products = JsonSerializer.Deserialize<List<Product>>(productData);
                // Assign the correct ProductBrand and ProductType to each product
                foreach (var product in products)
                {
                    product.Id = null;
                    if(product.CreatedDate == default)
                    {
                        product.CreatedDate = DateTimeOffset.UtcNow;
                    }
                }
                await _productsCollection.InsertManyAsync(products);
            }
        }
    }
}
