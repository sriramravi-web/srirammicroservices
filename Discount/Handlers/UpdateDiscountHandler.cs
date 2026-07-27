using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discount.Commands;
using Discount.DTOs;
using Discount.Extensions;
using Discount.Mappers;
using Discount.Repositories;
using Grpc.Core;
using MediatR;

namespace Discount.Handlers
{
    public class UpdateDiscountHandler : IRequestHandler<UpdateDiscountCommand, CouponDto>
    {
        public readonly IDiscountRepository _discountRepository;
        public UpdateDiscountHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;
            
        }
        public async Task<CouponDto> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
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

            // Converting command to Entity
            var coupon = request.ToEntity();

            var updated = await _discountRepository.UpdateDiscount(coupon);
            if(!updated)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Discount update failed for the product: {request.ProductName}"));
            }

            // Convert Entity to Dto
            return coupon.ToDto();
        }
    }
}