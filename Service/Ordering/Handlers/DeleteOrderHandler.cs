using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Ordering.Commands;
using Ordering.Entities;
using Ordering.Exceptions;
using Ordering.Repositories;

namespace Ordering.Handlers
{
    public class DeleteOrderHandler : IRequestHandler<DeleteOrderCommand, Unit>
    {
        public readonly IOrderRepository _orderRepository;
        private readonly ILogger<DelegatingHandler> _logger;

        public DeleteOrderHandler(IOrderRepository orderRepository, ILogger<DelegatingHandler> logger)
        {
            _orderRepository = orderRepository;   
            _logger= logger;         
        }
        public async Task<Unit> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var orderToDelete = await _orderRepository.GetByIdAsync(request.Id);
            if(orderToDelete == null) throw new OrderNotFoundException(nameof(Order), request.Id);
            await _orderRepository.DeleteAsync(orderToDelete);
            _logger.LogInformation($"Order with ID: {request.Id} has beeen deleted successfully");
            return Unit.Value;
        }
    }
}