using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace UMFIR.Shared
{
    public class OllamaStreamingClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public OllamaStreamingClient(string baseUrl = "http://localhost:11434")
        {
            _httpClient = new HttpClient();
            _baseUrl = baseUrl;
        }

        public async Task GenerateStreamAsync(string model, string prompt, Action<string> onToken)
        {
            var request = new
            {
                model = model,
                prompt = prompt,
                stream = true
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync($"{_baseUrl}/api/generate", content);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Error: {response.StatusCode}");
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);

            string line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var streamResponse = JsonSerializer.Deserialize<OllamaStreamResponse>(line);
                    if (streamResponse?.Response != null)
                    {
                        onToken(streamResponse.Response);
                    }

                    if (streamResponse?.Done == true)
                    {
                        break;
                    }
                }
                catch (JsonException)
                {
                    // Ignorar líneas que no sean JSON válido
                    continue;
                }
            }
        }

        public async Task ChatStreamAsync(string model, Message[] messages, Action<string> onToken)
        {
            var request = new
            {
                model = model,
                messages = messages,
                stream = true
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync($"{_baseUrl}/api/chat", content);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Error: {response.StatusCode}");
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);

            string line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var streamResponse = JsonSerializer.Deserialize<OllamaChatStreamResponse>(line);
                    if (streamResponse?.Message?.Content != null)
                    {
                        onToken(streamResponse.Message.Content);
                    }

                    if (streamResponse?.Done == true)
                    {
                        break;
                    }
                }
                catch (JsonException)
                {
                    continue;
                }
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
    public class Message
    {
        public string Role { get; set; } // "user", "assistant", "system"
        public string Content { get; set; }
    }

    // Modelos adicionales para streaming
    public class OllamaStreamResponse
    {
        public string Model { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Response { get; set; }
        public bool Done { get; set; }
    }

    public class OllamaChatStreamResponse
    {
        public string Model { get; set; }
        public DateTime CreatedAt { get; set; }
        public Message Message { get; set; }
        public bool Done { get; set; }
    }

    // Ejemplo de uso con streaming
    /*
    public class StreamingExample
    {
        public static async Task Main(string[] args)
        {
            var ollama = new OllamaStreamingClient();

            try
            {
                Console.WriteLine("=== Generación con Streaming ===");
                Console.Write("Respuesta: ");

                await ollama.GenerateStreamAsync(
                    "gemma2:2b",
                    "Cuenta una historia corta sobre un robot que aprende a cocinar",
                    token =>
                    {
                        Console.Write(token);
                    }
                );

                Console.WriteLine("\n\n=== Chat con Streaming ===");
                var messages = new[]
                {
                new Message { Role = "system", Content = "Eres un chef profesional." },
                new Message { Role = "user", Content = "Dame una receta fácil para principiantes" }
            };

                Console.Write("Chef: ");
                await ollama.ChatStreamAsync("gemma2:2b", messages, token =>
                {
                    Console.Write(token);
                });

                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }
            finally
            {
                ollama.Dispose();
            }
        }*/
}

