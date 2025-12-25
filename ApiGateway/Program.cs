using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseHttpsRedirection();

// Главная страница
app.MapGet("/", () => Results.Text("API Gateway is running on port 5000"));

// Создание заказа
app.MapPost("/api/orders", async (HttpContext context, IHttpClientFactory httpClientFactory) =>
{
    try
    {
        var client = httpClientFactory.CreateClient();
        var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();

        var response = await client.PostAsync("http://localhost:5001/api/orders",
            new StringContent(requestBody, Encoding.UTF8, "application/json"));

        var content = await response.Content.ReadAsStringAsync();
        return Results.Text(content, "application/json", (int)response.StatusCode);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

// Получение заказов пользователя
app.MapGet("/api/orders/user/{userId}", async (Guid userId, IHttpClientFactory httpClientFactory) =>
{
    try
    {
        var client = httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://localhost:5001/api/orders/user/{userId}");
        var content = await response.Content.ReadAsStringAsync();

        return Results.Text(content, "application/json", (int)response.StatusCode);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

// Получение информации о заказе
app.MapGet("/api/orders/{orderId}", async (Guid orderId, IHttpClientFactory httpClientFactory) =>
{
    try
    {
        var client = httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://localhost:5001/api/orders/{orderId}");
        var content = await response.Content.ReadAsStringAsync();

        return Results.Text(content, "application/json", (int)response.StatusCode);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

// Создание счета
app.MapPost("/api/accounts", async (HttpContext context, IHttpClientFactory httpClientFactory) =>
{
    try
    {
        var client = httpClientFactory.CreateClient();
        var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();

        var response = await client.PostAsync("http://localhost:5003/api/accounts",
            new StringContent(requestBody, Encoding.UTF8, "application/json"));

        var content = await response.Content.ReadAsStringAsync();
        return Results.Text(content, "application/json", (int)response.StatusCode);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

// Получение информации о счете
app.MapGet("/api/accounts/{userId}", async (Guid userId, IHttpClientFactory httpClientFactory) =>
{
    try
    {
        var client = httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://localhost:5003/api/accounts/{userId}");
        var content = await response.Content.ReadAsStringAsync();

        return Results.Text(content, "application/json", (int)response.StatusCode);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

// Пополнение счета
app.MapPost("/api/accounts/topup", async (HttpContext context, IHttpClientFactory httpClientFactory) =>
{
    try
    {
        var client = httpClientFactory.CreateClient();
        var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();

        var response = await client.PostAsync("http://localhost:5003/api/accounts/topup",
            new StringContent(requestBody, Encoding.UTF8, "application/json"));

        var content = await response.Content.ReadAsStringAsync();
        return Results.Text(content, "application/json", (int)response.StatusCode);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

// Тестовый эндпоинт
app.MapGet("/api/health", () =>
{
    return Results.Json(new
    {
        status = "healthy",
        services = new
        {
            orders = "http://localhost:5001",
            payments = "http://localhost:5003",
            gateway = "http://localhost:5000"
        },
        timestamp = DateTime.UtcNow
    });
});

app.Run();