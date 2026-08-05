using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventBus.Messages.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Newtonsoft.Json;
using Ordering.Data;
using Ordering.Entities;

namespace Ordering.Dispatcher
{
    public class OutboxMessageDispatcher(IServiceProvider serviceProvider, ILogger<OutboxMessageDispatcher> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                using var scope = serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<OrderContext>();
                var publishEndpoint =  scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();
                var pendingMessages = await dbContext.OutboxMessages
                                        .Where(x => x.ProcessedOn == null)
                                        .OrderBy(x => x.OccuredOn)
                                        .Take(20)
                                        .ToListAsync(stoppingToken);

                foreach(var message in pendingMessages)
                {
                    try
                    {
                        var orderCreatedEvent = JsonConvert.DeserializeObject<OrderCreatedEvent>(message.Content);
                        await publishEndpoint.Publish(orderCreatedEvent);

                        message.ProcessedOn = DateTime.UtcNow;
                        logger.LogInformation($"Published Outbox Message {message.Id}");
                    }
                    catch (System.Exception ex)
                    {
                         logger.LogError(ex, $"Failed to publish Outbox Message - {message.Id}");
                    }
                }

                await dbContext.SaveChangesAsync(stoppingToken);
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}