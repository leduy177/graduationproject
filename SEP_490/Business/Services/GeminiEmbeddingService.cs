using Business.IServices;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Business.Services
{
    public class GeminiEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _client = new();
        private readonly string _apiKey;

        public GeminiEmbeddingService(IConfiguration config)
        {
            _apiKey = config["Gemini:ApiKey"] ?? throw new Exception("Missing Gemini API key");
        }

        public async Task<float[]> CreateEmbeddingAsync(string text)
        {
            var body = new
            {
                model = "embedding-001",
                content = new { parts = new[] { new { text = text } } }
            };

            var res = await _client.PostAsync(
                $"https://generativelanguage.googleapis.com/v1beta/models/embedding-001:embedContent?key={_apiKey}",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );

            var json = await res.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("embedding", out var emb))
            {
                return emb.GetProperty("values").EnumerateArray()
                          .Select(v => v.GetSingle())
                          .ToArray();
            }

            if (doc.RootElement.TryGetProperty("error", out var err))
            {
                var msg = err.GetProperty("message").GetString();
                throw new Exception($"Gemini Embedding error: {msg}");
            }

            throw new Exception("Invalid response from Gemini embedding API.");
        }
    }
}
