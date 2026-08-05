using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Ordering.Commands
{
    public record DeleteOrderCommand: IRequest<Unit>
    {
        public int Id { get; set; }
        public Guid CorrelationId { get; set; }
    }
}