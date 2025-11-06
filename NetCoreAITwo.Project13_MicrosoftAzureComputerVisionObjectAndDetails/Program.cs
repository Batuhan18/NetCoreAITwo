using System.Net.Http.Headers;
using System.Text.Json;
class Program
{
    static async Task Main(string[] args)
    {
        // string imagePath = "C:\\Users\\batuh\\OneDrive\\Desktop\\foto.jpg";
        Console.WriteLine("Lütfen resim dosya yolunu giriniz: ");
        string imagePath = Console.ReadLine();
        string subscriptionKey = "";
        string endpoint = "https://batu-vision-ai.cognitiveservices.azure.com/";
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

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"❌ Hata: {response.StatusCode}");
                Console.WriteLine("Yanıt: " + result);
                return;
            }

            JsonDocument json = JsonDocument.Parse(result);
            JsonElement root = json.RootElement;

            Console.WriteLine("📸 Görsel Analizi Sonucu");
            Console.WriteLine(new string('-', 40));

            // Caption
            if (root.TryGetProperty("captionResult", out JsonElement caption))
            {
                if (caption.TryGetProperty("text", out JsonElement textElement) &&
                    caption.TryGetProperty("confidence", out JsonElement confElement))
                {
                    string text = textElement.GetString();
                    double confidence = confElement.GetDouble();
                    Console.WriteLine($"\nAçıklama: {text}");
                    Console.WriteLine($"Güven: %{confidence * 100:0.00}");
                }
            }

            // Tags
            if (root.TryGetProperty("tagsResult", out JsonElement tags))
            {
                if (tags.TryGetProperty("values", out JsonElement tagValues) && tagValues.GetArrayLength() > 0)
                {
                    Console.WriteLine("\n--- Etiketler ---");
                    foreach (var tag in tagValues.EnumerateArray())
                    {
                        if (tag.TryGetProperty("name", out JsonElement nameElement) &&
                            tag.TryGetProperty("confidence", out JsonElement confElement))
                        {
                            string name = nameElement.GetString();
                            double confidence = confElement.GetDouble();
                            Console.WriteLine($"{name,-30} %{confidence * 100:0.0}");
                        }
                    }
                }
            }


        }
    }


}