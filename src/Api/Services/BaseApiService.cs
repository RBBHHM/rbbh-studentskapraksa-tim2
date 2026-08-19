using System.Diagnostics;

namespace DataProductsPortal.Services;

/// <summary>
/// Base service za sve API pozive.
/// Backend vraća:
/// - 200 OK → direktan DTO
/// - 4xx/5xx → ProblemDetails { "detail": "error message" }
/// </summary>
public abstract class BaseApiService
{
    protected static readonly System.Text.Json.JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = null, // Očekuje PascalCase od backend-a
    };

    public static System.Text.Json.JsonSerializerOptions JsonOptions => _jsonOptions;

    private static void LogException(string operation, Exception ex)
    {
        Console.Error.WriteLine($"{operation} failed: {ex}");
    }

    private readonly HttpClient _httpClient;

    protected BaseApiService(
        IHttpClientFactory httpClientFactory,
        string clientName = "DataProducts"
    )
    {
        _httpClient = httpClientFactory.CreateClient(clientName);
    }

    protected HttpClient Http => _httpClient;

    /// <summary>
    /// Helper: parsira ProblemDetails "detail" field iz error response-a
    /// </summary>
    private static string ParseErrorDetail(string errorContent)
    {
        try
        {
            var problemDetails = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(
                errorContent,
                _jsonOptions
            );
            return problemDetails?.GetValueOrDefault("detail")?.ToString() ?? errorContent;
        }
        catch
        {
            return errorContent;
        }
    }

    /// <summary>
    /// GET → vraća DTO ili null ako error
    /// </summary>
    protected async Task<T?> GetAsync<T>(string endpoint) where T : class
    {
        try
        {
            var response = await Http.GetAsync(endpoint);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                LogException(nameof(GetAsync), new HttpRequestException($"Status: {response.StatusCode}, Detail: {ParseErrorDetail(errorContent)}"));
                return null;
            }

            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
        }
        catch (Exception ex)
        {
            LogException(nameof(GetAsync), ex);
            throw;
        }
    }

    /// <summary>
    /// GET → vraća List<T> (prazan ako error)
    /// </summary>
    protected async Task<List<T>> GetListAsync<T>(string endpoint) where T : class
    {
        try
        {
            Debug.WriteLine($"📡 [BaseApiService.GetListAsync<{typeof(T).Name}>] Calling: {endpoint}");
            var response = await Http.GetAsync(endpoint);

            Debug.WriteLine($"📡 [BaseApiService.GetListAsync<{typeof(T).Name}>] Response Status: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"❌ [BaseApiService.GetListAsync<{typeof(T).Name}>] Error Response: {errorContent}");
                LogException(nameof(GetListAsync), new HttpRequestException($"Status: {response.StatusCode}, Detail: {ParseErrorDetail(errorContent)}"));
                return new List<T>();
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            Debug.WriteLine($"📡 [BaseApiService.GetListAsync<{typeof(T).Name}>] Response Body Length: {responseBody.Length} characters");
            Debug.WriteLine($"📡 [BaseApiService.GetListAsync<{typeof(T).Name}>] Response Body Preview (first 500 chars): {(responseBody.Length > 500 ? responseBody.Substring(0, 500) + "..." : responseBody)}");

            var result = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<T>>(responseBody, _jsonOptions);
            var list = result?.ToList() ?? new List<T>();

            Debug.WriteLine($"✅ [BaseApiService.GetListAsync<{typeof(T).Name}>] Deserialized {list.Count} items");
            return list;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ [BaseApiService.GetListAsync<{typeof(T).Name}>] EXCEPTION!");
            Debug.WriteLine($"   Exception Type: {ex.GetType().FullName}");
            Debug.WriteLine($"   Message: {ex.Message}");
            Debug.WriteLine($"   StackTrace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                Debug.WriteLine($"   Inner Exception: {ex.InnerException.GetType().FullName}");
                Debug.WriteLine($"   Inner Message: {ex.InnerException.Message}");
            }
            LogException(nameof(GetListAsync), ex);
            return new List<T>();
        }
    }

    /// <summary>
    /// POST → vraća samo success/fail
    /// </summary>
    protected async Task<bool> PostAsync<TRequest>(string endpoint, TRequest data) where TRequest : class
    {
        try
        {
            var response = await Http.PostAsJsonAsync(endpoint, data);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.Error.WriteLine($"POST failed: {ParseErrorDetail(errorContent)}");
            }
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            LogException(nameof(PostAsync), ex);
            return false;
        }
    }

    /// <summary>
    /// POST → vraća (success, errorMessage)
    /// </summary>
    protected async Task<(bool success, string? error)> PostWithErrorAsync<TRequest>(
        string endpoint,
        TRequest data
    ) where TRequest : class
    {
        try
        {
            var response = await Http.PostAsJsonAsync(endpoint, data);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                Console.Error.WriteLine($"POST failed: {detail}");
                return (false, detail);
            }
            return (true, null);
        }
        catch (Exception ex)
        {
            LogException(nameof(PostWithErrorAsync), ex);
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// POST → vraća (success, createdDTO, errorMessage) - za create operacije gdje trebamo ID
    /// </summary>
    protected async Task<(bool success, TResponse? value, string? error)> PostWithResultAsync<TRequest, TResponse>(
        string endpoint,
        TRequest data
    )
        where TRequest : class
        where TResponse : class
    {
        try
        {
            var response = await Http.PostAsJsonAsync(endpoint, data);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                var detail = ParseErrorDetail(content);
                return (false, null, detail);
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions);
            return result != null
                ? (true, result, null)
                : (false, null, "Prazan odgovor od servera");
        }
        catch (Exception ex)
        {
            LogException(nameof(PostWithResultAsync), ex);
            return (false, null, ex.Message);
        }
    }

    /// <summary>
    /// PUT → vraća samo success/fail
    /// </summary>
    protected async Task<bool> PutAsync<TRequest>(string endpoint, TRequest data) where TRequest : class
    {
        try
        {
            var response = await Http.PutAsJsonAsync(endpoint, data);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.Error.WriteLine($"PUT failed: {ParseErrorDetail(errorContent)}");
            }
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            LogException(nameof(PutAsync), ex);
            return false;
        }
    }

    /// <summary>
    /// PUT → vraća (success, errorMessage)
    /// </summary>
    protected async Task<(bool success, string? error)> PutWithErrorAsync<TRequest>(
        string endpoint,
        TRequest data
    ) where TRequest : class
    {
        try
        {
            var response = await Http.PutAsJsonAsync(endpoint, data);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                Console.Error.WriteLine($"PUT failed: {detail}");
                return (false, detail);
            }
            return (true, null);
        }
        catch (Exception ex)
        {
            LogException(nameof(PutWithErrorAsync), ex);
            return (false, ex.Message);
        }
    }

    /// <summary>
    /// PATCH → vraća (success, updatedDTO, errorMessage)
    /// </summary>
    protected async Task<(bool success, TResponse? value, string? error)> PatchAsync<TRequest, TResponse>(
        string endpoint,
        TRequest data
    )
        where TRequest : class
        where TResponse : class
    {
        try
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), endpoint)
            {
                Content = JsonContent.Create(data),
            };

            var response = await Http.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                var detail = ParseErrorDetail(content);
                Console.Error.WriteLine($"PATCH failed: {detail}");
                return (false, null, detail);
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions);
            return result != null
                ? (true, result, null)
                : (false, null, "Prazan odgovor od servera");
        }
        catch (Exception ex)
        {
            LogException(nameof(PatchAsync), ex);
            return (false, null, ex.Message);
        }
    }

    /// <summary>
    /// DELETE → vraća samo success/fail
    /// </summary>
    protected async Task<bool> DeleteAsync(string endpoint)
    {
        try
        {
            var response = await Http.DeleteAsync(endpoint);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.Error.WriteLine($"DELETE failed: {ParseErrorDetail(errorContent)}");
            }
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            LogException(nameof(DeleteAsync), ex);
            return false;
        }
    }

    /// <summary>
    /// GET by product ID → vraća DTO ili null
    /// </summary>
    protected async Task<T?> GetByProductAsync<T>(string endpoint) where T : class
    {
        try
        {
            var response = await Http.GetAsync(endpoint);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                LogException(nameof(GetByProductAsync), new HttpRequestException($"Status: {response.StatusCode}, Detail: {ParseErrorDetail(errorContent)}"));
                return null;
            }

            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
        }
        catch (Exception ex)
        {
            LogException(nameof(GetByProductAsync), ex);
            return null;
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // NEW: Result<T> Pattern Methods (Consistent Error Handling)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// GET → vraća Result&lt;T&gt; sa podacima ili greškom
    /// </summary>
    protected async Task<Result<T>> GetWithResultAsync<T>(string endpoint) where T : class
    {
        try
        {
            var response = await Http.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                return Result<T>.Failure(detail, (int)response.StatusCode);
            }

            var data = await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
            return data != null
                ? Result<T>.Success(data)
                : Result<T>.Failure("Prazan odgovor od servera");
        }
        catch (Exception ex)
        {
            LogException(nameof(GetWithResultAsync), ex);
            return Result<T>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// GET list → vraća Result&lt;List&lt;T&gt;&gt; (prazna lista ako nema podataka)
    /// </summary>
    protected async Task<Result<List<T>>> GetListWithResultAsync<T>(string endpoint) where T : class
    {
        try
        {
            var response = await Http.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                return Result<List<T>>.Failure(detail, (int)response.StatusCode);
            }

            var result = await response.Content.ReadFromJsonAsync<IEnumerable<T>>(_jsonOptions);
            var list = result?.ToList() ?? new List<T>();
            return Result<List<T>>.Success(list);
        }
        catch (Exception ex)
        {
            LogException(nameof(GetListWithResultAsync), ex);
            return Result<List<T>>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// POST → vraća Result (void operacija)
    /// </summary>
    protected async Task<Result> PostWithResultAsync<TRequest>(string endpoint, TRequest data) where TRequest : class
    {
        try
        {
            var response = await Http.PostAsJsonAsync(endpoint, data);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                return Result.Failure(detail, (int)response.StatusCode);
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            LogException(nameof(PostWithResultAsync), ex);
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// POST → vraća Result&lt;TResponse&gt; sa kreiranim entitetom
    /// </summary>
    protected async Task<Result<TResponse>> PostWithDataResultAsync<TRequest, TResponse>(
        string endpoint,
        TRequest data
    )
        where TRequest : class
        where TResponse : class
    {
        try
        {
            var response = await Http.PostAsJsonAsync(endpoint, data);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                return Result<TResponse>.Failure(detail, (int)response.StatusCode);
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions);
            return result != null
                ? Result<TResponse>.Success(result)
                : Result<TResponse>.Failure("Prazan odgovor od servera");
        }
        catch (Exception ex)
        {
            LogException(nameof(PostWithDataResultAsync), ex);
            return Result<TResponse>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// PUT → vraća Result (void operacija)
    /// </summary>
    protected async Task<Result> PutWithResultAsync<TRequest>(string endpoint, TRequest data) where TRequest : class
    {
        try
        {
            var response = await Http.PutAsJsonAsync(endpoint, data);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                return Result.Failure(detail, (int)response.StatusCode);
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            LogException(nameof(PutWithResultAsync), ex);
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// PATCH → vraća Result&lt;TResponse&gt; sa ažuriranim entitetom
    /// </summary>
    protected async Task<Result<TResponse>> PatchWithResultAsync<TRequest, TResponse>(
        string endpoint,
        TRequest data
    )
        where TRequest : class
        where TResponse : class
    {
        try
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), endpoint)
            {
                Content = JsonContent.Create(data)
            };

            var response = await Http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                return Result<TResponse>.Failure(detail, (int)response.StatusCode);
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions);
            return result != null
                ? Result<TResponse>.Success(result)
                : Result<TResponse>.Failure("Prazan odgovor od servera");
        }
        catch (Exception ex)
        {
            LogException(nameof(PatchWithResultAsync), ex);
            return Result<TResponse>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// DELETE → vraća Result (void operacija)
    /// </summary>
    protected async Task<Result> DeleteWithResultAsync(string endpoint)
    {
        try
        {
            var response = await Http.DeleteAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var detail = ParseErrorDetail(errorContent);
                return Result.Failure(detail, (int)response.StatusCode);
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            LogException(nameof(DeleteWithResultAsync), ex);
            return Result.Failure(ex.Message);
        }
    }
}
