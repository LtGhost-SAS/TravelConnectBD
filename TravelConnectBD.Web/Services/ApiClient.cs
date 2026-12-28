using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TravelConnectBD.BLL.DTOs;

namespace TravelConnectBD.Web.Services;

public class ApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiClient(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public string ApiBaseUrl
        => CreateClient().BaseAddress?.ToString().TrimEnd('/') ?? string.Empty;

    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("TravelConnectApi");
        var token = _httpContextAccessor.HttpContext?.User.FindFirst("JwtToken")?.Value;
        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    public async Task<ServiceResult<T>> GetAsync<T>(string uri, CancellationToken ct = default)
    {
        var response = await CreateClient().GetAsync(uri, ct);
        return await ReadResultAsync<T>(response, ct);
    }

    public async Task<ServiceResult<T>> PostAsync<T>(string uri, object? body = null, CancellationToken ct = default)
    {
        var client = CreateClient();
        var response = body is null
            ? await client.PostAsync(uri, null, ct)
            : await client.PostAsJsonAsync(uri, body, ct);
        return await ReadResultAsync<T>(response, ct);
    }

    public async Task<ServiceResult<T>> PutAsync<T>(string uri, object body, CancellationToken ct = default)
    {
        var response = await CreateClient().PutAsJsonAsync(uri, body, ct);
        return await ReadResultAsync<T>(response, ct);
    }

    public async Task<ServiceResult<T>> DeleteAsync<T>(string uri, CancellationToken ct = default)
    {
        var response = await CreateClient().DeleteAsync(uri, ct);
        return await ReadResultAsync<T>(response, ct);
    }

    public async Task<ServiceResult<T>> PostMultipartAsync<T>(string uri, MultipartFormDataContent content, CancellationToken ct = default)
    {
        var response = await CreateClient().PostAsync(uri, content, ct);
        return await ReadResultAsync<T>(response, ct);
    }

    private static async Task<ServiceResult<T>> ReadResultAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var result = await response.Content.ReadFromJsonAsync<ServiceResult<T>>(JsonOptions, ct);
            if (result is not null)
            {
                return result;
            }
        }
        catch
        {
            // Fall through to status code error
        }

        return ServiceResult<T>.Fail($"API error ({(int)response.StatusCode}).", (int)response.StatusCode);
    }
}
