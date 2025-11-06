using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        var apiKey = "";
        Console.Write("Please input text here: ");
        var inputText = Console.ReadLine();

        using (var client = new HttpClient())
        {
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new { inputs = inputText };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api-inference.huggingface.co/models/dslim/bert-base-NER", content);
            var responseString = await response.Content.ReadAsStringAsync();

            Console.WriteLine("\n🎭 NER Çıktısı\n");

            using (var doc = JsonDocument.Parse(responseString))
            {
                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in root.EnumerateArray())
                    {
                        PrintEntity(item);
                    }
                }
                else if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("error", out var error))
                    {
                        Console.WriteLine($"❌ API Error: {error.GetString()}");
                    }
                    else if (root.TryGetProperty("entities", out var entities) && entities.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in entities.EnumerateArray())
                        {
                            PrintEntity(item);
                        }
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Beklenmeyen JSON yapısı:");
                        Console.WriteLine(responseString);
                    }
                }
                else
                {
                    Console.WriteLine("⚠️ Tanımlanamayan JSON tipi döndü:");
                    Console.WriteLine(responseString);
                }
            }
        }
    }

    static void PrintEntity(JsonElement item)
    {
        string entity = item.GetProperty("entity_group").GetString();
        string word = item.GetProperty("word").GetString();
        double score = Math.Round(item.GetProperty("score").GetDouble() * 100, 2);

        Console.WriteLine($" --> {word}");
        Console.WriteLine($"    |-Türü:   {entity}");
        Console.WriteLine($"    |-Güven: %{score}");
    }
}
