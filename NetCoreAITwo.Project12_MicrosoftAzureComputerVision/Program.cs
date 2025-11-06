using System.Net.Http.Headers;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        string imagePath = "C:\\Users\\batuh\\OneDrive\\Desktop\\images.jpg";
        string subscriptionKey = "";
        string endpoint = "https://batu-vision-ai.cognitiveservices.azure.com/";

        // En güncel API versiyonu
        string apiUrl = $"{endpoint}computervision/imageanalysis:analyze?api-version=2024-02-01&features=caption,tags,objects";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Görsel dosyası bulunamadı: " + imagePath);
            return;
        }

        byte[] imageBytes = await File.ReadAllBytesAsync(imagePath);

        using (HttpClient client = new HttpClient())
        using (ByteArrayContent content = new ByteArrayContent(imageBytes))
        {
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", subscriptionKey);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            HttpResponseMessage response = await client.PostAsync(apiUrl, content);
            string result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                JsonDocument json = JsonDocument.Parse(result);
                JsonElement root = json.RootElement;

                Console.WriteLine("📸 Görsel Analizi Sonucu");
                Console.WriteLine(new string('-', 40));

                // 📖 Caption (Açıklama)
                if (root.TryGetProperty("captionResult", out JsonElement caption))
                {
                    string text = caption.GetProperty("text").GetString();
                    double confidence = caption.GetProperty("confidence").GetDouble();
                    Console.WriteLine($"Açıklama: {text} (Güven: %{confidence * 100:0.00})");
                }

                // 🏷️ Etiketler (Tags)
                if (root.TryGetProperty("tagsResult", out JsonElement tags))
                {
                    Console.WriteLine("\nEtiketler:");
                    foreach (var tag in tags.GetProperty("values").EnumerateArray())
                    {
                        string name = tag.GetProperty("name").GetString();
                        double confidence = tag.GetProperty("confidence").GetDouble();
                        Console.WriteLine($" - {name} (%{confidence * 100:0.0})");
                    }
                }

                Console.WriteLine(new string('-', 40));
            }
            else
            {
                Console.WriteLine($"❌ Hata oluştu ({response.StatusCode})");
                Console.WriteLine("Yanıt: " + result);
            }
        }
    }
}
