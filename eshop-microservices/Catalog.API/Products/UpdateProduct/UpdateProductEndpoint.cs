using Carter;
using Catalog.API.Products.CreateProduct;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Products.UpdateProduct
{
    public class UpdateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> Category { get; set; } = new();
        public string ImageFile { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
    public record UpdateProductRequest(Guid Id, UpdateProductDto Product);
    public record UpdateProductResponse(bool IsSuccess);
    public class UpdateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("Products/{id}", async ([FromRoute] Guid id, [FromBody] UpdateProductDto Product, ISender sender) =>
            {
                var result = await sender.Send(new UpdateProductCommad(id, Product));
                var reponse = result.Adapt<UpdateProductResponse>();
                return Results.Ok(reponse);
            }).WithName("UpdateProduct")
            .Produces<UpdateProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);
        }
    }
}
