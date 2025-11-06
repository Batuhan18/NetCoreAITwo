using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

class Program
{
    static async Task Main(string[] args)
    {
        string apiKey = "";
        string model = "gemini-2.5-flash";
        string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        string context = "Sen bir yapay zeka içerik planyacısısın. Kullanıcının fikrine göre içreik üretmesine yardım edeceksin. Fikri aldıktan sonra kullanıcıya doğru sorularu sorarak ve onu yönlendirecek ve sonunda içerik planınını" +
            "çıkaracaksın";

        Console.Write("Bir fikrin mi var?: ");

        string userInput = Console.ReadLine();
        string userPrompt = $"{context}\n\n Kullanıcının fikri: {userInput}\n Şimdi ona adım adım sorular sormaya başla.";

        for (int i = 0; i < 5; i++)
        {
            string question = await SendToGemini(apiKey, endpoint, userPrompt);
            Console.WriteLine($"Agent: {question}");

            Console.Write("Sen: ");
            string answer = Console.ReadLine();

            userPrompt += $"\n\nKullanıcının Cevabı: {answer}\n Yeni sorunu sor.";
        }
        string finalPrompt = $"{userPrompt}\n\n Artık yeterli bilgiye sahipsin. Kullanıcı için detaylı bir içerik planı oluştur";
        string finalOutput = await SendToGemini(apiKey, endpoint, finalPrompt);

        Console.WriteLine("\n Nihai İçerik Planı: \n" + finalOutput);
    }

    static async Task<string> SendToGemini(string apiKey, string endpoint, string prompt)
    {
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text=prompt
                        }
                    }
                }
            }
        };
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var response = await client.PostAsync(endpoint, content);
        var responseText = await response.Content.ReadAsStringAsync();

        try
        {
            var doc = JsonDocument.Parse(responseText);
            return doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
        }
        catch (Exception)
        {

            return "Bir hata oluştu!";
        }
    }
}