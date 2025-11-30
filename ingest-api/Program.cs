var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddSingleton<PdfService>();
builder.Services.AddSingleton<ChunkService>();
//builder.Services.AddSingleton<EmbeddingService>();
builder.Services.AddSingleton<BigQueryService>();

builder.Services.AddHttpClient<EmbeddingService>();

// Explicitly configure Kestrel
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(int.Parse(port));
});

//var app = builder.Build();

try
{
    var app = builder.Build();
    Console.WriteLine("✅ App built successfully");



    app.MapGet("/", () => Results.Ok("Service is running"));


    // Map endpoints
    app.MapPost("/ingest", async (
        HttpRequest request,
        PdfService pdf,
        ChunkService chunker,
        EmbeddingService embedder,
        BigQueryService bq) =>
    {
        var file = request.Form.Files[0];
        var text = await pdf.ExtractText(file);

        var chunks = chunker.Split(text, 500); // 500 token chunks

        foreach (var c in chunks)
        {
            var embedding = await embedder.GenerateEmbeddingAsync(c);
            //await bq.Insert(c, embedding);
            await bq.InsertAsync(Guid.NewGuid().ToString(), c, embedding);
        }

        return Results.Ok(new { message = "Document ingested successfully", chunks = chunks.Count });
    });

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine("❌ Startup failure: " + ex);
    throw;
}

