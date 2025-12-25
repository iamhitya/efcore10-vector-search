using EFCore10VectorSimilaritySearch.Database;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<DataSeeder>();
builder.Services.AddEmbeddingGenerator(
    new OllamaEmbeddingGenerator(builder.Configuration["Ollama:Url"], "mxbai-embed-large"));

builder.Services.AddDbContextPool<ApplicationDbContext>((provider, options) =>
{
    var seeder = provider.GetRequiredService<DataSeeder>();

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
        .UseAsyncSeeding(async (context, _, ct) =>
        {
            await seeder.SeedAsync(context, ct);
        });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await db.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/openapi/v1.json", "EF Core 10 Vector Search API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.MapPost("/api/search", async (
    string query,
    ApplicationDbContext db,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator) =>
{
    var embeddingResult = await embeddingGenerator.GenerateAsync([query]);
    var queryVector = new SqlVector<float>(embeddingResult.Single().Vector);

    var results = db.Documents
        .OrderBy(d =>
            EF.Functions.VectorDistance(
                "cosine",
                d.Embedding,
                queryVector))
        .Take(5)
        .Select(d => new
        {
            d.Id,
            d.Title,
            d.Content,
            Distance = EF.Functions.VectorDistance(
                "cosine",
                d.Embedding,
                queryVector)
        })
        .AsNoTracking()
        .ToList();

    return Results.Ok(results);
});

app.Run();