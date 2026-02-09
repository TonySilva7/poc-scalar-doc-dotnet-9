using Microsoft.AspNetCore.Mvc;
using ScalarDemo.Application.DTOs;
using ScalarDemo.Application.Services;

namespace ScalarDemo.Api.Endpoints;

public static class ProductsEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products")
            .WithTags("Products")
            .WithOpenApi();

        group.MapPost("/", async (CreateProductDto dto, ProductService service) =>
        {
            try
            {
                var product = await service.CreateAsync(dto);
                return Results.Created($"/products/{product.Id}", product);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("CreateProduct");

        group.MapGet("/", async (ProductService service) =>
        {
            var products = await service.GetAllAsync();
            return Results.Ok(products);
        })
        .WithName("GetProducts");

        group.MapGet("/{id:guid}", async (Guid id, ProductService service) =>
        {
            var product = await service.GetByIdAsync(id);
            return product is not null ? Results.Ok(product) : Results.NotFound();
        })
        .WithName("GetProductById");
    }
}
