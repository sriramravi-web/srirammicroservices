using EventBus.Messages.Events;
using MassTransit;
using Ordering.Repositories;

namespace Ordering.EventBusConsumer
{
    public class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
    {
        public readonly ILogger<PaymentFailedConsumer> _logger;
        public readonly IOrderRepository _orderRepository;
        public PaymentFailedConsumer(IOrderRepository orderRepository, ILogger<PaymentFailedConsumer> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
            
        }
        public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
        {
            var order = await _orderRepository.GetByIdAsync(context.Message.OrderId);
            if(order == null)
            {
                _logger.LogWarning($"Order not found for {context.Message.OrderId} for the - correlationId - {context.Message.CorrelationId}");
                return;
            }
            order.Status = Entities.OrderStatus.Failed;
            await _orderRepository.UpdateAsync(order);
            _logger.LogInformation($"Order Id - {context.Message.OrderId} marked as failed. Reason - {context.Message.Reason}");
        }
    }
}