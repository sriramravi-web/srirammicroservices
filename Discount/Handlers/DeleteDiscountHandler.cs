using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discount.Commands;
using Discount.Extensions;
using Discount.Repositories;
using MediatR;

namespace Discount.Handlers
{
    public class DeleteDiscountHandler : IRequestHandler<DeleteDiscountCommand, bool>
    {
        public readonly IDiscountRepository _discountRepository;
        public DeleteDiscountHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
        }
        public async Task<bool> Handle(DeleteDiscountCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.ProductName))
            {
                var ValidationErrors = new Dictionary<string, string>()
                {
                    {"ProductName","Product Name must not be Empty" }
                };
                throw GrpcErrorHelper.CreateValidationException(ValidationErrors);
            }

            var deleted = await _discountRepository.DeleteDiscount(request.ProductName);
            return deleted;
        }
    }
}