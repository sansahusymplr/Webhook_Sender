using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5102");
var app = builder.Build();

app.MapPost("/webhooks/payment-succeeded", async (HttpContext context) =>
{
    using var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();
    var bodyBytes = Encoding.UTF8.GetBytes(body);
    var expectedSignature = Convert.ToBase64String(HMACSHA256.HashData(Encoding.UTF8.GetBytes("shared-secret"), bodyBytes));
    var receivedSignature = context.Request.Headers["X-Signature"].ToString();
    var eventId = context.Request.Headers["X-Event-Id"].ToString();

    Console.WriteLine($"Received webhook - Event ID: {eventId}");
    Console.WriteLine($"Signature valid: {expectedSignature == receivedSignature}");
    Console.WriteLine($"Body: {body}");

    return Results.Ok();
});

app.Run();
