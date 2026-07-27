using BuildingBlocks;
using BuildingBlocks.CQRS;
using Catalog.API.Models;
using FluentValidation;
using Mapster;
using Marten;

namespace Catalog.API.Products.CreateProduct
{

    public record CreateProdcutCommand(CreateProductDto Product) : ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);

    public class CreateProductCommandValidator : AbstractValidator<CreateProdcutCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Product.Name).NotEmpty().WithMessage("product name is required");
        }
    }

    internal class CreateProductHandler(IDocumentSession _session) : ICommandHandler<CreateProdcutCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProdcutCommand request, CancellationToken cancellationToken)
        {
            var product = request.Product.Adapt<Product>();
            _session.Store(product);
            await _session.SaveChangesAsync();
            return new CreateProductResult(product.Id);
        }
    }
}
