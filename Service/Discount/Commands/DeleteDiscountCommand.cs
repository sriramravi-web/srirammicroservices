using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Discount.Commands
{
    public record DeleteDiscountCommand(string ProductName): IRequest<bool>;
}