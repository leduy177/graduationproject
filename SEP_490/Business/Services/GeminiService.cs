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
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _client = new();
        private readonly string _apiKey;
        private readonly string _model;

        public GeminiService(IConfiguration config)
        {
            _apiKey = config["Gemini:ApiKey"] ?? throw new Exception("Missing Gemini API key");
            _model = config["Gemini:Model"] ?? "gemini-2.0-flash-exp";
        }

        public async Task<string> GenerateAsync(string prompt)
        {
            var body = new
            {
                contents = new[]
                {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
            };

            // ✅ Dùng endpoint mới v1beta (v2.0 models nằm trong namespace này)
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

            var res = await _client.PostAsync(
                url,
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );

            var json = await res.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            // Kiểm tra lỗi
            if (doc.RootElement.TryGetProperty("error", out var error))
            {
                var msg = error.GetProperty("message").GetString();
                throw new Exception($"Gemini API error: {msg}");
            }

            // Lấy text trả về
            if (doc.RootElement.TryGetProperty("candidates", out var candidates))
            {
                var text = candidates[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return text ?? "Không có phản hồi từ Gemini.";
            }

            return "Không có dữ liệu trả về.";
        }
    }
}
