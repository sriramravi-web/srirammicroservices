using System.Reflection;
using Discount.Extensions;
using Discount.Handlers;
using Discount.Repositories;
using Discount.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var assemblies = new Assembly[]
{
  Assembly.GetExecutingAssembly(),
  typeof(CreateDiscountHandler).Assembly  
};
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));

builder.Services.AddScoped<IDiscountRepository, DiscountRepository>();
builder.Services.AddGrpc();

var app = builder.Build();

// Migrate the db
app.MigrateDatabase<Program>();
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<DiscountService>();
});
app.Run();
