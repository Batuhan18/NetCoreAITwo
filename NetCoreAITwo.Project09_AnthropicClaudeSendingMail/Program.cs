using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
class Program
{
    static async Task Main(string[] args)
    {
        string apiKey = "";
        string prompt = "Bana yazılım geliştirici pozisyonu için hazırlanan, profesyonel ama samimi tonda bir iş başvuru epostası yazar mısın?" +
            "Adım Batuhan, 2 yıldır .Net geliştiricisiyim, ekip çalışmasına yatkınım, ve uzaktan çalışmaya uygunum.";

        using var client = new HttpClient();
        client.BaseAddress = new Uri("https://api.anthropic.com/");
        client.DefaultRequestHeaders.Add("x-api-key", apiKey);
        client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var requestBody = new
        {
            model = "claude-3-opus-20240229",
            max_tokens = 1000,
            temperature = 0.5,
            messgaes = new[]
            {
                new
                {
                    role="user",
                    content=prompt
                }
            }
        };
        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("v1/messages", jsonContent);
        var responString = await response.Content.ReadAsStringAsync();

        var json = JsonNode.Parse(responString);
        string? textContent = json?["content"]?[0]?["text"]?.ToString();

        Console.WriteLine("Oluşturulan E-Posta");
        Console.WriteLine(textContent);
    }

}