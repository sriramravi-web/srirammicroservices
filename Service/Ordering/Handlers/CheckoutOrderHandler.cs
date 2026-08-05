using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Ordering.Commands;
using Ordering.Mappers;
using Ordering.Repositories;

namespace Ordering.Handlers
{
    public class CheckoutOrderHandler : IRequestHandler<CheckoutOrderCommand, int>
    {
        public readonly IOrderRepository _orderRepository;
        public readonly ILogger<CheckoutOrderHandler> _logger;
        public CheckoutOrderHandler(IOrderRepository orderRepository, ILogger<CheckoutOrderHandler> logger)
        {
            _logger = logger;
            _orderRepository = orderRepository;            
        }
        public async Task<int> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
        {
            var orderEntity = request.ToEntity();
            var generatedOrder = await _orderRepository.AddAsync(orderEntity);
            var outboxMessage = OrderMapper.ToOutboxMessage(generatedOrder, request.CorrelationId);
            await _orderRepository.AddOutboxMessageAsync(outboxMessage);
            _logger.LogInformation($"Order with {generatedOrder.Id} successfully created with Outbox Message and correlation id: {request.CorrelationId}");
            return generatedOrder.Id;
        }
    }
}