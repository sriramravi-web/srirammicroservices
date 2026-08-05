using Common.Logging;
using EventBus.Messages.Common;
using EventBus.Messages.Events;
using MassTransit;
using Ordering.Data;
using Ordering.Dispatcher;
using Ordering.EventBusConsumer;
using Ordering.Extensions;
using Polly;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog Configuration
builder.Host.UseSerilog(Logging.ConfigureLogger);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddApplicationServices();
builder.Services.AddInfraServices(builder.Configuration);
builder.Services.AddHostedService<OutboxMessageDispatcher>();

builder. Services.AddMassTransit(cfg =>
{
    // Mark as consumer
    cfg.AddConsumer<BasketOrderingConsumer>();
    cfg.AddConsumer<PaymentCompletedConsumer>();
    cfg.AddConsumer<PaymentFailedConsumer>();

    cfg.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["EventBusSettings:HostAddress"]);

        // Provide the queue name with consumer settings
        cfg.ReceiveEndpoint(EventBusConstant.BasketCheckoutQueue, c =>
        {
            c.ConfigureConsumer<BasketOrderingConsumer>(ctx);
        });

        // Payment completed Event
        cfg.ReceiveEndpoint(EventBusConstant.PaymentCompletedQueue, c =>
        {
            c.ConfigureConsumer<PaymentCompletedConsumer>(ctx);
        });

        // Payment failed Event
        cfg.ReceiveEndpoint(EventBusConstant.PaymentFailedQueue, c =>
        {
            c.ConfigureConsumer<PaymentFailedConsumer>(ctx);
        });
    });
});

var app = builder.Build();

app.MigrateDatabase<OrderContext>((context, services) =>
{
    var logger = services.GetService<ILogger<OrderContextSeed>>();
    OrderContextSeed.SeedAsync(context, logger).Wait();
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
