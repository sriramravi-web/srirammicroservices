using EventBus.Messages.Events;
using MassTransit;
using MediatR;
using Ordering.Mappers;

namespace Ordering.EventBusConsumer
{
    public class BasketOrderingConsumer(IMediator mediator, ILogger<BasketOrderingConsumer> logger) : IConsumer<BasketCheckoutEvent>
    {

        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            using var scope = logger.BeginScope($"Consuming Basket Checkout Event for the - correlationId - {context.Message.CorrelationId}");
            var command = context.Message.ToCheckoutOrderCommand();
            var result = await mediator.Send(command);
            logger.LogInformation($"Bascker Checkout Event completed successfully");
        }
    }
}