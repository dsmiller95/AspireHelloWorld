using Microsoft.AspNetCore.Mvc;

namespace AspirePostgresRag.ApiService.Endpoints;

public static class HelloWorld
{
    public static void MapHelloWorldEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/hello", (HelloRequest request) => request.Greeting + " " + request.Name)
            .WithName("Hello world")
            .WithSummary("Returns a greeting message based on the provided name and greeting.");
    }
    
    record HelloRequest(string Name, Greeting Greeting) : IHaveExample
    {
        public static object GetExample() => new HelloRequest("World", Greeting.Hello);
    }

    enum Greeting
    {
        Hello = 1,
        Hi = 2,
        Greetings = 3,
    }
    
    record Product : IHaveExample
    {
        public Product(string Name, decimal Price, float? Rating)
        {
            this.Id = Guid.NewGuid();
            this.Name = Name;
            this.Price = Price;
            this.Rating = Rating;
        }

        public static object GetExample() => new Product("Drill", 19.99m, 4f);
        public Guid Id { get; init; }
        public string Name { get; init; }
        public decimal Price { get; init; }
        public float? Rating { get; init; }
    }
    
    private static List<Product> Products = new List<Product>
    {
        new Product("Drill", 19.99m, 1),
        new Product("Hammer", 9.99m, 2),
        new Product("Saw", 14.99m, null)
    };
    
    record CreateProductRequest(string Name, decimal Price, float? Rating) : IHaveExample
    {
        public static object GetExample() => new CreateProductRequest("Screwdriver", 12.99m, 3);
    }
    
    record PatchProductRequest( bool IncludeName, string? Name, bool IncludePrice, decimal? Price, bool IncludeRating, float? Rating) : IHaveExample
    {
        public static object GetExample() => new CreateProductRequest("Screwdriver", 12.99m, 3);
    }

    private class PaginationParameters
    {
        [FromQuery]
        public int Offset { get; set; }
        [FromQuery]
        public int PageSize { get; set; }
    }

    private class PaginatedResult<T>
    {
        public required List<T> Result { get; set; }
        public required int Offset { get; set; }
        public required int PageSize { get; set; }
    }
    
    public static void MapProductsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/products", (CreateProductRequest request) =>
                {
                    var newProduct = new Product(request.Name, request.Price, request.Rating);
                    Products.Add(newProduct);
                    // return Results.Created(newProduct);
                })
            .WithName("CreateProduct");
        
        endpoints.MapPatch("/products/{id:guid}", (Guid id, PatchProductRequest request) =>
                {
                    var product = Products.FirstOrDefault(p => p.Id == id);
                    if (product == null) return Results.NotFound();

                    if (request.IncludeName && request.Name != null)
                    {
                        product = product with { Name = request.Name };
                    }
                    if (request.IncludePrice && request.Price.HasValue)
                    {
                        product = product with { Price = request.Price.Value };
                    }
                    if (request.IncludeRating && request.Rating.HasValue)
                    {
                        product = product with { Rating = request.Rating };
                    }

                    return Results.Ok(product);
                })
            .WithName("PatchProduct");

        endpoints.MapGet("/products", (int offset = 0, int pageSize = 10) =>
            {
                pageSize = Math.Clamp(pageSize, 1, 100);
                var result = new PaginatedResult<Product>
                {
                    Result = Products.Skip(offset).Take(pageSize).ToList(),
                    Offset = offset,
                    PageSize = pageSize,
                };
                return result;
            })
            .WithName("GetProducts")
            .WithSummary("Returns a list of products.");
    }
}
