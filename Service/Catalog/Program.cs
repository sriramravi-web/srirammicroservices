
using Catalog.Data;
using Catalog.Handlers;
using Catalog.Repositories;
using Common.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Serilog;
using System.Reflection;
using System.Threading.Tasks;

namespace Catalog
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Serilog Configuration
            builder.Host.UseSerilog(Logging.ConfigureLogger);
            
            // Register customer serializers
            BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));
            BsonSerializer.RegisterSerializer(new DateTimeOffsetSerializer(BsonType.String));

            // Add services to the container.

            builder.Services.AddControllers();

            // Add swagger services
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Register Mediatr
            var assemblies = new Assembly[]
                {
                    Assembly.GetExecutingAssembly(),
                    typeof(GetAllProductBrandsHandler).Assembly
                };
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));

            // Custom Services
            builder.Services.AddScoped<IBrandRepository, BrandRepository>();
            builder.Services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            var app = builder.Build();

            // Seed Mongodb with initial data
            using (var scope = app.Services.CreateScope())
            {
                var config = scope.ServiceProvider.GetRequiredService<IConfiguration>(); ;
                await DatabaseSeeder.SeedAsync(config);
            }

            app.UseMiddleware<CorrelationIdMiddleware>();

            // Configure the HTTP request pipeline.
           
            // Enable Swagger middleware
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
