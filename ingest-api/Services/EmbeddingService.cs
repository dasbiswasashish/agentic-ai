using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Google.Apis.Auth.OAuth2;

public class EmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _projectId;
    private readonly string _location;
    private readonly string _modelId;

    public EmbeddingService(IConfiguration config, HttpClient httpClient)
    {
        _httpClient = httpClient;
        _projectId = config["Vertex:ProjectId"] ?? throw new ArgumentNullException("ProjectId");
        _location = config["Vertex:Location"] ?? "us-central1";
        _modelId = config["Vertex:ModelId"] ?? throw new ArgumentNullException("ModelId");
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        // Build the REST API URL
        var url = $"https://{_location}-aiplatform.googleapis.com/v1/projects/{_projectId}/locations/{_location}/publishers/google/models/{_modelId}:predict";

        // Payload format for Vertex embeddings
        var payload = new
        {
            instances = new[]
            {
                    new { content = text }
                }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(payload)
        };

        // Use GOOGLE_APPLICATION_CREDENTIALS env var
        GoogleCredential cred = await GoogleCredential.GetApplicationDefaultAsync();
        if (cred.IsCreateScopedRequired)
        {
            cred = cred.CreateScoped("https://www.googleapis.com/auth/cloud-platform");
        }

        // Token via ITokenAccess interface
        var tokenAccess = cred.UnderlyingCredential as ITokenAccess;
        if (tokenAccess == null)
        {
            throw new InvalidOperationException("Credential does not support token access. Use a service account JSON.");
        }

        string accessToken = await tokenAccess.GetAccessTokenForRequestAsync();
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        // Send request
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        //Console.WriteLine($"Response {response}");

        var json = await response.Content.ReadAsStringAsync();
        //Console.WriteLine($"Json Response {json}");
        using var doc = JsonDocument.Parse(json);

        // Vertex AI embeddings response: predictions[0].embedding
        //var embArray = doc.RootElement.GetProperty("predictions")[0].GetProperty("embedding").EnumerateArray();
        //return embArray.Select(e => e.GetSingle()).ToArray();
        // var values = doc.RootElement
        // .GetProperty("predictions")[0]
        // .GetProperty("embeddings")
        // .GetProperty("values")
        // .EnumerateArray()
        // .Select(v => v.GetSingle())
        // .ToArray();
        // return values;
        var root = doc.RootElement;

        if (!root.TryGetProperty("predictions", out var predictions))
            throw new Exception($"Vertex AI did not return predictions. Raw: {json}");

        var first = predictions[0];

        if (!first.TryGetProperty("embeddings", out var embedding))
            throw new Exception($"Vertex AI did not return embedding. Raw: {json}");

        if (!embedding.TryGetProperty("values", out var values))
            throw new Exception($"Embedding object has no 'values' array. Raw: {json}");

        var vector = values.EnumerateArray()
                           .Select(x => x.GetSingle())
                           .ToArray();

        return vector;

    }
}
