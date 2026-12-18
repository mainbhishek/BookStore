using System.Net.Http.Json;
using System.Text.Json;
using BookStore.Web.Models;

namespace BookStore.Web.Services;

public sealed class BookStoreApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly HttpClient _http;
    public BookStoreApiClient(HttpClient http) => _http = http;

    public Task<AuthResponseDto> RegisterAsync(RegisterFormModel m) =>
        SendAsync<AuthResponseDto>(() => _http.PostAsJsonAsync("api/auth/register", new { m.Email, m.Password, m.DisplayName }));

    public Task<AuthResponseDto> LoginAsync(LoginFormModel m) =>
        SendAsync<AuthResponseDto>(() => _http.PostAsJsonAsync("api/auth/login", new { m.Email, m.Password }));

    public async Task<IReadOnlyList<BookDto>> GetBooksAsync(string? search = null)
    {
        var url = string.IsNullOrWhiteSpace(search) ? "api/books" : $"api/books?search={Uri.EscapeDataString(search)}";
        return await SendAsync<List<BookDto>>(() => _http.GetAsync(url));
    }

    public Task<BookDto> GetBookAsync(Guid id) => SendAsync<BookDto>(() => _http.GetAsync($"api/books/{id}"));

    public Task<BookDto> CreateBookAsync(BookFormModel m) =>
        SendAsync<BookDto>(() => _http.PostAsJsonAsync("api/books", m));

    public Task<BookDto> UpdateBookAsync(Guid id, BookFormModel m) =>
        SendAsync<BookDto>(() => _http.PutAsJsonAsync($"api/books/{id}", m));

    public async Task DeleteBookAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/books/{id}");
        await EnsureSuccessAsync(response);
    }

    public Task<CartDto> GetCartAsync() => SendAsync<CartDto>(() => _http.GetAsync("api/cart"));

    public Task<CartDto> AddToCartAsync(Guid bookId, int quantity = 1) =>
        SendAsync<CartDto>(() => _http.PostAsJsonAsync("api/cart/items", new { BookId = bookId, Quantity = quantity }));

    public Task<CartDto> UpdateCartItemAsync(Guid itemId, int quantity) =>
        SendAsync<CartDto>(() => _http.PutAsJsonAsync($"api/cart/items/{itemId}", new { Quantity = quantity }));

    public async Task RemoveCartItemAsync(Guid itemId)
    {
        var response = await _http.DeleteAsync($"api/cart/items/{itemId}");
        await EnsureSuccessAsync(response);
    }

    public Task<OrderDto> CheckoutAsync(CheckoutFormModel m) =>
        SendAsync<OrderDto>(() => _http.PostAsJsonAsync("api/orders/checkout", m));

    public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync() =>
        await SendAsync<List<OrderDto>>(() => _http.GetAsync("api/orders"));

    public async Task<IReadOnlyList<ReviewDto>> GetReviewsAsync(Guid bookId) =>
        await SendAsync<List<ReviewDto>>(() => _http.GetAsync($"api/books/{bookId}/reviews"));

    public Task<ReviewDto> CreateReviewAsync(Guid bookId, ReviewFormModel m) =>
        SendAsync<ReviewDto>(() => _http.PostAsJsonAsync($"api/books/{bookId}/reviews", new { m.Rating, m.Comment }));

    public async Task<IReadOnlyList<InventoryAlertDto>> GetOpenAlertsAsync() =>
        await SendAsync<List<InventoryAlertDto>>(() => _http.GetAsync("api/admin/alerts"));

    public async Task AcknowledgeAlertAsync(Guid id)
    {
        var response = await _http.PostAsync($"api/admin/alerts/{id}/acknowledge", null);
        await EnsureSuccessAsync(response);
    }

    private async Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> send)
    {
        var response = await send();
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions)) ?? throw new InvalidOperationException("Empty API response.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        var message = TryExtractError(body);
        if (string.IsNullOrWhiteSpace(message))
            message = (int)response.StatusCode == 401 ? "Unauthorized. Please sign in again." : $"Request failed ({(int)response.StatusCode}).";
        throw new ApiClientException(message, (int)response.StatusCode);
    }

    private static string? TryExtractError(string body)
    {
        try
        {
            var error = JsonSerializer.Deserialize<ApiErrorDto>(body, JsonOptions);
            if (!string.IsNullOrWhiteSpace(error?.Error)) return error.Error;
            if (error?.Errors is { Count: > 0 }) return string.Join(" ", error.Errors.SelectMany(x => x.Value));
            return error?.Title;
        }
        catch { return null; }
    }
}

public sealed class ApiClientException : Exception
{
    public ApiClientException(string message, int statusCode) : base(message) => StatusCode = statusCode;
    public int StatusCode { get; }
}
