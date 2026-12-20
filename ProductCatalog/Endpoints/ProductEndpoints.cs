using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Data;
using ProductCatalog.Models;

namespace ProductCatalog.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/products")
            .WithTags("Products");

        group.MapPost("/", CreateProduct)
                .WithSummary("Creates a product")
                .WithDescription("Creates a product and returns its generated identifier")
                .Produces<ProductResponse>(StatusCodes.Status201Created)
                .ProducesValidationProblem();

        group.MapGet("/", GetProducts);
        group.MapGet("/{id:int}", GetProduct);
        group.MapPut("/{id:int}", UpdateProduct);
        group.MapDelete("/{id:int}", DeleteProduct);

        return group;
    }

    private static async Task<Ok<ProductResponse[]>> GetProducts(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var products = await db.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .Select(product => new ProductResponse(
                product.Id,
                product.Name,
                product.Price))
            .ToArrayAsync(cancellationToken);

        return TypedResults.Ok(products);
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound>> GetProduct(
        int id,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new ProductResponse(item.Id, item.Name, item.Price))
            .SingleOrDefaultAsync(cancellationToken);

        return product is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(product);
    }

    private static async Task<Results<Created<ProductResponse>, BadRequest<string>>> CreateProduct(
        CreateProductRequest request,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var validationError = Validate(request.Name, request.Price);
        if (validationError is not null)
        {
            return TypedResults.BadRequest(validationError);
        }

        var product = new ProductEntity();
        product.Update(request.Name.Trim(), request.Price);

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        var response = new ProductResponse(product.Id, product.Name, product.Price);
        return TypedResults.Created($"/api/products/{product.Id}", response);
    }

    private static async Task<Results<NoContent, NotFound, BadRequest<string>>> UpdateProduct(
        int id,
        UpdateProductRequest request,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var validationError = Validate(request.Name, request.Price);
        if (validationError is not null)
        {
            return TypedResults.BadRequest(validationError);
        }

        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null)
        {
            return TypedResults.NotFound();
        }

        product.Update(request.Name.Trim(), request.Price);
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, NotFound>> DeleteProduct(
        int id,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null)
        {
            return TypedResults.NotFound();
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.NoContent();
    }

    private static string? Validate(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Name is required.";
        }

        if (name.Trim().Length > 200)
        {
            return "Name must be 200 characters or fewer.";
        }

        if (price <= 0)
        {
            return "Price must be greater than zero.";
        }

        return null;
    }
}