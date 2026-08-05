using EventBus.Messages.Events;
using MassTransit;
using Ordering.Repositories;

namespace Ordering.EventBusConsumer
{
    public class PaymentCompletedConsumer : IConsumer<PaymentCompletedEvent>
    {
        public readonly ILogger<PaymentCompletedConsumer> _logger;
        public readonly IOrderRepository _orderRepository;
        public PaymentCompletedConsumer(IOrderRepository orderRepository, ILogger<PaymentCompletedConsumer> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
            
        }
        public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
        {
            var order = await _orderRepository.GetByIdAsync(context.Message.OrderId);
            if(order == null)
            {
                _logger.LogWarning($"Order not found for {context.Message.OrderId} for the - correlationId - {context.Message.CorrelationId}");
                return;
            }
            order.Status = Entities.OrderStatus.Paid;
            await _orderRepository.UpdateAsync(order);
            _logger.LogInformation($"Order Id - {context.Message.OrderId} marked as paid.");
        }
    }
}