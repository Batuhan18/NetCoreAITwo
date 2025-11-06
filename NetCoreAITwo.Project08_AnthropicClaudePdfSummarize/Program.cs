using UglyToad.PdfPig;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;

class Program
{
    static async Task Main(string[] args)
    {
        string pdfPath = "Pdf yolunu buraya gir";
        string apiKey = "";

        if (!File.Exists(pdfPath))
        {
            Console.WriteLine("Pdf dosyası bulunamadı'");
            return;
        }
        string pdfText = "";
        using (var document = PdfDocument.Open(pdfPath))
        {
            foreach (var page in document.GetPages())
            {
                pdfText += page.Text + "\n";
            }
        }
        string prompt = $"Aşağıdaki metni detaylıca özetler misin?\n\n{pdfText}";
        using var client = new HttpClient();
        client.BaseAddress = new Uri("https://api.anthropic.com/");
        client.DefaultRequestHeaders.Add("x-api-key", apiKey);
        client.DefaultRequestHeaders.Add("atnhropic-version", "2023-06-01");
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var requestBody = new
        {
            model = "claude-3-opus-20240229",
            max_tokens = 1000,
            temprature = 0.5,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = prompt
                }
            }
        };
        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        var response = await client.PostAsync("v1/messages", jsonContent);
        var responseString = await response.Content.ReadAsStringAsync();

        Console.WriteLine("Claude Pdf Özeti");
        Console.WriteLine(responseString);
    }
}