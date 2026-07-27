using BuildingBlocks.CQRS;
using Catalog.API.Models;
using Catalog.API.Products.CreateProduct;
using Marten;

namespace Catalog.API.Products.UpdateProduct
{
    public record UpdateProductCommad(Guid Id, UpdateProductDto Product) : ICommand<UpdateProductResult>;
    public record UpdateProductResult(bool IsSuccess);
    public class UpdateProductHandler(IDocumentSession session) : ICommandHandler<UpdateProductCommad, UpdateProductResult>
    {
        public async Task<UpdateProductResult> Handle(UpdateProductCommad request, CancellationToken cancellationToken)
        {
            var product = await session.LoadAsync<Product>(request.Id, cancellationToken);
            if (product == null)
            {
                throw new DirectoryNotFoundException();
            }
            product.Name = request.Product.Name;
            product.Description = request.Product.Description;
            product.Category = request.Product.Category;
            product.ImageFile = request.Product.ImageFile;
            product.Price = request.Product.Price;
            session.Update(product);
            await session.SaveChangesAsync(cancellationToken);
            return new UpdateProductResult(true);
        }
    }
}
