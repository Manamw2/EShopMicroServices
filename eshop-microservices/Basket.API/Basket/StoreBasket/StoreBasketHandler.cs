using Basket.API.Data;
using Basket.API.Models;
using BuildingBlocks.CQRS;
using Discount.Grpc;
using FluentValidation;
using NetTopologySuite.Index.HPRtree;
using System.Windows.Input;

namespace Basket.API.Basket.StoreBasket
{
    public record StoreBasketCommand(ShoppingCart Basket) : ICommand<StoreBasketResult>;
    public record StoreBasketResult(string UserName);

    public class StoreBasketCommandValidator : AbstractValidator<StoreBasketCommand>
    {
        public StoreBasketCommandValidator()
        {
            RuleFor(x => x.Basket).NotNull().WithMessage("Basket can't be null");
            RuleFor(x => x.Basket.UserName).NotEmpty().WithMessage("User Name is required").When(x => x.Basket != null);
        }
    }

    public class StoreBasketHandler(
            IBasketRepository basketRepository,
            DiscountProtoService.DiscountProtoServiceClient discountProtoService
        ) 
        : ICommandHandler<StoreBasketCommand, StoreBasketResult>
    {
        public async Task<StoreBasketResult> Handle(StoreBasketCommand request, CancellationToken cancellationToken)
        {
            await CalculateDiscount(request.Basket, cancellationToken);
            await basketRepository.StoreBasketAsync(request.Basket, cancellationToken);
            return new StoreBasketResult(request.Basket.UserName);
        }
        private async Task CalculateDiscount(ShoppingCart cart, CancellationToken cancellationToken)
        {
            foreach (ShoppingCartItem item in cart.ShoppingCartItems)
            {
                var coupon = await discountProtoService.GetDiscountAsync(new GetDiscountRequest { ProductName = item.ProductName }, cancellationToken: cancellationToken);
                item.Price -= coupon.Amount;
            }
        }
    }
}
