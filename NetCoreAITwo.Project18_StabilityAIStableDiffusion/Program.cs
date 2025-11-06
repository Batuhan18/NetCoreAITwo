using System.Text;
using System.Net.Http.Headers;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("👨‍💻 Prompt'tan Görsel Üretici V1 - Stability AI");
        Console.Write("Lütfen prompt girin: ");
        string prompt = Console.ReadLine();
        string apiKey = "";
        string engineId = "stable-diffusion-xl-1024-v1-0";
        string apiUrl = $"https://api.stability.ai/v1/generation/{engineId}/text-to-image";


        using var httpclient = new HttpClient();
        httpclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        httpclient.DefaultRequestHeaders.Add("Accept", "application/json");
        var requestBody = new
        {
            text_prompts = new[]
            {
                new
                {
                    text = prompt
                }
            },
            cfg_scale = 7,
            height = 1024,
            width = 1024,
            steps = 30,
            samples = 1
        };

        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var response = await httpclient.PostAsync(apiUrl, jsonContent);
        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Hata: " + response.StatusCode);
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine(error);
            return;
        }

        var responseString = await response.Content.ReadAsStringAsync();
        var responseJson = JsonDocument.Parse(responseString);

        string base64Image = responseJson.RootElement.GetProperty("artifacts")[0].GetProperty("base64").GetString();

        byte[] imageBytes = Convert.FromBase64String(base64Image);
        string fileName = $"generated_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
        await File.WriteAllBytesAsync(fileName, imageBytes);
        Console.WriteLine($"👌 Görsel başarıyla oluşturuldu ve kaydedildi: {fileName}");

        Console.ReadLine();
    }
}