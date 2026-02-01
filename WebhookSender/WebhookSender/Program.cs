using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

var client = new HttpClient();
client.DefaultRequestHeaders.ConnectionClose = true;
var payload = new
{
    paymentId = "PAY-12345",
    orderId = "ORD-67890",
    status = "succeeded",
    amount = 99.99
};

var json = JsonSerializer.Serialize(payload);
var bodyBytes = Encoding.UTF8.GetBytes(json);
var signature = Convert.ToBase64String(HMACSHA256.HashData(Encoding.UTF8.GetBytes("shared-secret"), bodyBytes));

for (int attempt = 0; attempt < 5; attempt++)
{
    var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:5102/webhooks/payment-succeeded")
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };
    request.Headers.Add("X-Signature", signature);
    request.Headers.Add("X-Event-Id", Guid.NewGuid().ToString());


    try
    {
        Console.WriteLine($"Attempt {attempt + 1}: Sending to {request.RequestUri}");
        var response = await client.SendAsync(request);
        Console.WriteLine($"Response: {response.StatusCode} from {response.RequestMessage?.RequestUri}");
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Success: {response.StatusCode}");
            return;
        }
        Console.WriteLine($"Attempt {attempt + 1} failed: {response.StatusCode}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Attempt {attempt + 1} error: {ex.Message}");
    }

    if (attempt < 4)
        await Task.Delay((int)Math.Pow(2, attempt) * 1000);
}

Console.WriteLine("Failed after 5 attempts");
