using System.Text.Json;
using Google.Cloud.BigQuery.V2;

public class BigQueryService
{
    private readonly BigQueryClient _client;

    public BigQueryService()
    {
        _client = BigQueryClient.Create("agentic-ingest");
    }

    public async Task Insert(string chunk, float[] embedding)
    {
        var row = new BigQueryInsertRow
        {
            ["id"] = Guid.NewGuid().ToString(),
            ["chunk_text"] = chunk,
            ["embedding"] = embedding
        };

        await _client.InsertRowsAsync("rag_data", "documents", new[] { row });
    }

    public async Task InsertAsync(string id, string chunkText, float[] embedding)
    {
        // SQL with parameter for repeated field
        string sql = $@"
            INSERT INTO `agentic-ingest.rag_data.documents`
            (id, chunk_text, embedding)
            VALUES (@id, @chunk_text, @embedding)
        ";

        var parameters = new List<BigQueryParameter>
        {
            new BigQueryParameter("id", BigQueryDbType.String, id),
            new BigQueryParameter("chunk_text", BigQueryDbType.String, chunkText),

            // REPEATED FLOAT requires ARRAY<FLOAT64>
            new BigQueryParameter("embedding", BigQueryDbType.Array, embedding.Select(e => (double)e).ToArray())
        };

        await _client.ExecuteQueryAsync(sql, parameters);
    }

    public async Task InsertByDML(string chunk, float[] embedding)
    {
        var client = await BigQueryClient.CreateAsync("agentic-ingest");

        string jsonEmbedding = JsonSerializer.Serialize(embedding);

        string sql = $@"
        INSERT INTO `agentic-ingest.rag_data.documents`
        (chunk_text, embedding)
        VALUES (@chunk, @embedding)";

        var parameters = new[]
        {
            new BigQueryParameter("chunk", BigQueryDbType.String, chunk),
            new BigQueryParameter("embedding", BigQueryDbType.String,
                JsonSerializer.Serialize(embedding))
        };

        await client.ExecuteQueryAsync(sql, parameters);
    }

}
