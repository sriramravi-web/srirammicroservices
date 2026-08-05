using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ordering.Commands;
using Ordering.DTOs;
using Ordering.Mappers;
using Ordering.Queries;

namespace Ordering.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class OrderController : ControllerBase
    {
        public readonly IMediator _mediator;
        public readonly ILogger<OrderController> _logger;
        public OrderController(IMediator mediator, ILogger<OrderController> logger)
        {
            _logger = logger;
            _mediator = mediator;            
        }

        [HttpGet("{userName}", Name = "GetOrdersByUserName")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByUserName(string userName)
        {
            var query = new GetOrderList(userName);
            var orders = await _mediator.Send(query);
            _logger.LogInformation($"Orders fetched for user: {userName}");
            return Ok(orders);
        }

        [HttpPost(Name = "CheckoutOrder")]
        public async Task<ActionResult<int>> CheckoutOrder([FromBody] CreateOrderDto createOrderDto)
        {
            // Extract correlation id - x-correlation-id
            var correlationId = HttpContext.Request.Headers["x-correlation-id"].FirstOrDefault() ?? Guid.NewGuid().ToString();
            var command = createOrderDto.ToCommand();
            command.CorrelationId = Guid.Parse(correlationId);

            var result = await _mediator.Send(command);
            _logger.LogInformation($"Order created with id: {result}, correlationId: {correlationId}");
            return Ok(result);
        }

        [HttpPut(Name = "UpdateOrder")]
        public async Task<IActionResult> UpdateOrder([FromBody]OrderDto dto)
        {
            // Extract correlation id - x-correlation-id
            var correlationId = HttpContext.Request.Headers["x-correlation-id"].FirstOrDefault() ?? Guid.NewGuid().ToString();
            
            var command = dto.ToCommand();
            command.CorrelationId = Guid.Parse(correlationId);

            await _mediator.Send(command);
            _logger.LogInformation($"Order updated with id : {dto.Id}, correlationId: {correlationId}");
            
            return NoContent();
        }

        [HttpDelete("{id}", Name ="DeleteOrder")]
        public async Task<IActionResult> DeleteOrder([FromRoute] int id)
        {
            // Extract correlation id - x-correlation-id
            var correlationId = HttpContext.Request.Headers["x-correlation-id"].FirstOrDefault() ?? Guid.NewGuid().ToString();
            
            var command = new DeleteOrderCommand{Id = id, CorrelationId = Guid.Parse(correlationId)};
            
            await _mediator.Send(command);
            _logger.LogInformation($"Order deleted with id: {id}, correlationId: {correlationId}");

            return NoContent();
        }
    }
}