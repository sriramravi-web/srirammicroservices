using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discount.Commands;
using Discount.DTOs;
using Discount.Extensions;
using Discount.Repositories;
using Grpc.Core;
using MediatR;
using Discount.Mappers;

namespace Discount.Handlers
{
    public class CreateDiscountHandler : IRequestHandler<CreateDiscountCommand, CouponDto>
    {
        public readonly IDiscountRepository _discountRepository;
        public CreateDiscountHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
            
        }
        public async Task<CouponDto> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            // Input Validations
            var ValidationErrors = new Dictionary<string, string>();
            if(string.IsNullOrWhiteSpace(request.ProductName))
            {
                ValidationErrors["ProductName"]="Product Name must not be Empty";
            }
            if(string.IsNullOrWhiteSpace(request.Description))
            {
                ValidationErrors["Description"]="Product Description must not be Empty";
            }
            if(request.Amount <= 0)
            {
                ValidationErrors["Amount"]="Amount must be Greater than 0";
            }
            if(ValidationErrors.Any())
            {
                throw GrpcErrorHelper.CreateValidationException(ValidationErrors);
            }

            // Convert to Entity
            var coupon = request.ToEntity();

            // Save to database
            var created = await _discountRepository.CreateDiscount(coupon);
            if(!created)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"Could not create discount for product: {request.ProductName}"));
            }

            // return Dto
            return coupon.ToDto();
        }
    }
}