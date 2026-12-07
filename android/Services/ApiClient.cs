using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace NexSync.Android.Services;

public sealed class ApiClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly CookieContainer _cookies = new();
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private string? _accessToken;
    private string? _csrfToken;
    private bool _disposed;
    private bool _sessionRestored;
    private readonly object _initLock = new();

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ApiClient()
    {
        var handler = new HttpClientHandler
        {
            CookieContainer = _cookies,
            UseCookies = true
        };
        _http = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
        // Delay session restore to avoid timing issues with Android initialization
        _sessionRestored = false;
    }

    private string BaseUrl => ApiConfig.BaseUrl.TrimEnd('/');

    private void EnsureSessionRestored()
    {
        if (_sessionRestored) return;
        lock (_initLock)
        {
            if (_sessionRestored) return;
            RestoreSession();
            _sessionRestored = true;
        }
    }

    private void RestoreSession()
    {
        try
        {
            _accessToken = SecureStore.GetAccessToken();
            var saved = Preferences.Default.Get<string?>("nexsync_refresh_cookie", null);
            if (!string.IsNullOrEmpty(saved))
            {
                try { _cookies.Add(new Uri(BaseUrl + "/"), new Cookie("refreshToken", saved) { Path = "/api" }); } catch { }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[ApiClient] RestoreSession failed: {ex.Message}");
        }
    }

    private void PersistRefreshCookie()
    {
        try
        {
            EnsureSessionRestored();
            var uri = ResolveUri("api/auth");
            var c = _cookies.GetCookies(uri)["refreshToken"] ?? _cookies.GetCookies(new Uri(BaseUrl + "/"))["refreshToken"];
            if (c is not null && !string.IsNullOrEmpty(c.Value))
                Preferences.Default.Set("nexsync_refresh_cookie", c.Value);
        }
        catch { }
    }

    private void ClearRefreshCookie()
    {
        try
        {
            EnsureSessionRestored();
            foreach (Cookie c in _cookies.GetCookies(new Uri(BaseUrl + "/")))
                c.Expired = true;
        }
        catch { }
        try
        {
            Preferences.Default.Remove("nexsync_refresh_cookie");
        }
        catch { }
    }

    public string? AccessToken
    {
        get
        {
            EnsureSessionRestored();
            return _accessToken;
        }
    }

    public string? CsrfToken => _csrfToken;

    public void SetAccessToken(string? token)
    {
        EnsureSessionRestored();
        _accessToken = token;
        SecureStore.SetAccessToken(token);
    }

    public void SetCsrfToken(string? token)
    {
        _csrfToken = token;
    }

    private string? CurrentDeviceId => SecureStore.CurrentDeviceId;

    private bool IsDeviceRegistration(HttpRequestMessage req)
    {
        var path = req.RequestUri?.IsAbsoluteUri == true
            ? req.RequestUri.AbsolutePath
            : req.RequestUri?.OriginalString ?? "";
        return path.EndsWith("/api/devices", StringComparison.OrdinalIgnoreCase);
    }

    private Uri ResolveUri(string path)
    {
        if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return new Uri(path);
        path = path.TrimStart('/');
        // BaseUrl already ends in /api while call sites pass "api/..." paths; drop the duplicate segment.
        if (BaseUrl.EndsWith("/api", StringComparison.OrdinalIgnoreCase)
            && path.StartsWith("api/", StringComparison.OrdinalIgnoreCase))
            path = path["api/".Length..];
        return new Uri($"{BaseUrl}/{path}");
    }

    private async Task<HttpResponseMessage> SendWithAuthAsync(
        HttpRequestMessage request, bool allowRefresh, CancellationToken ct)
    {
        EnsureSessionRestored();
        
        if (!string.IsNullOrEmpty(_accessToken) && request.Headers.Authorization is null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

        if (!string.IsNullOrEmpty(_csrfToken) && !request.Headers.Contains("X-CSRF-Token"))
            request.Headers.Add("X-CSRF-Token", _csrfToken);

        if (!string.IsNullOrEmpty(CurrentDeviceId)
            && !request.Headers.Contains("X-Device-Id")
            && !IsDeviceRegistration(request))
            request.Headers.Add("X-Device-Id", CurrentDeviceId!);

        var res = await _http.SendAsync(request, ct);
        if (res.Headers.TryGetValues("X-CSRF-Token", out var csrfValues))
            _csrfToken = csrfValues.FirstOrDefault();

        PersistRefreshCookie();

        if (res.StatusCode != HttpStatusCode.Unauthorized || !allowRefresh)
            return res;

        res.Dispose();
        var refreshed = await TryRefreshAsync(ct);
        if (!refreshed)
        {
            var denied = new HttpResponseMessage(HttpStatusCode.Unauthorized);
            denied.RequestMessage = request;
            return denied;
        }

        var retry = await CloneRequestAsync(request, ct);
        if (!string.IsNullOrEmpty(_accessToken))
            retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        if (!string.IsNullOrEmpty(_csrfToken) && !retry.Headers.Contains("X-CSRF-Token"))
            retry.Headers.Add("X-CSRF-Token", _csrfToken);
        if (!string.IsNullOrEmpty(CurrentDeviceId)
            && !retry.Headers.Contains("X-Device-Id")
            && !IsDeviceRegistration(retry))
            retry.Headers.Add("X-Device-Id", CurrentDeviceId!);

        var res2 = await _http.SendAsync(retry, ct);
        if (res2.Headers.TryGetValues("X-CSRF-Token", out var csrfValues2))
            _csrfToken = csrfValues2.FirstOrDefault();

        PersistRefreshCookie();
        return res2;
    }

    private async Task<bool> TryRefreshAsync(CancellationToken ct)
    {
        await _refreshLock.WaitAsync(ct);
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Post, ResolveUri("api/auth/refresh"));
            if (!string.IsNullOrEmpty(_csrfToken))
                req.Headers.Add("X-CSRF-Token", _csrfToken);
            var res = await _http.SendAsync(req, ct);
            if (res.Headers.TryGetValues("X-CSRF-Token", out var csrfValues))
                _csrfToken = csrfValues.FirstOrDefault();
            PersistRefreshCookie();
            if (!res.IsSuccessStatusCode) return false;
            var body = await res.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(body);
            var token = doc.RootElement.GetProperty("accessToken").GetString();
            if (string.IsNullOrEmpty(token)) return false;
            if (doc.RootElement.TryGetProperty("csrfToken", out var csrfProp) && csrfProp.ValueKind == JsonValueKind.String)
                _csrfToken = csrfProp.GetString();
            SetAccessToken(token);
            return true;
        }
        catch { return false; }
        finally { _refreshLock.Release(); }
    }

    private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage original, CancellationToken ct)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri);
        foreach (var h in original.Headers)
            clone.Headers.TryAddWithoutValidation(h.Key, h.Value);
        if (original.Content is not null)
        {
            var bytes = await original.Content.ReadAsByteArrayAsync(ct);
            var content = new ByteArrayContent(bytes);
            foreach (var h in original.Content.Headers)
                content.Headers.TryAddWithoutValidation(h.Key, h.Value);
            clone.Content = content;
        }
        return clone;
    }

    public async Task<(HttpResponseMessage Response, JsonDocument? Doc)> SendAsync(
        HttpMethod method, string path, object? body = null,
        Dictionary<string, string>? headers = null, bool allowRefresh = true, CancellationToken ct = default)
    {
        var req = new HttpRequestMessage(method, ResolveUri(path));
        if (headers is not null)
            foreach (var kv in headers)
                req.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body, JsonOpts);
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }
        var res = await SendWithAuthAsync(req, allowRefresh, ct);
        JsonDocument? doc = null;
        var raw = await res.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(raw))
            try { doc = JsonDocument.Parse(raw); } catch { }
        return (res, doc);
    }

    public async Task<(HttpResponseMessage Response, JsonDocument? Doc)> UploadAsync(
        string path, Stream fileStream, string fileName, string contentType,
        Dictionary<string, string>? headers = null, IProgress<int>? progress = null, CancellationToken ct = default)
    {
        using var form = new MultipartFormDataContent();
        var sc = new StreamContent(fileStream);
        sc.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        form.Add(sc, "file", fileName);

        var req = new HttpRequestMessage(HttpMethod.Post, ResolveUri(path));
        if (headers is not null)
            foreach (var kv in headers)
                req.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
        req.Content = form;

        var res = await SendWithAuthAsync(req, true, ct);
        PersistRefreshCookie();
        JsonDocument? doc = null;
        var raw = await res.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(raw))
            try { doc = JsonDocument.Parse(raw); } catch { }
        return (res, doc);
    }

    public async Task<HttpResponseMessage> DownloadAsync(string path, CancellationToken ct = default)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, ResolveUri(path));
        return await SendWithAuthAsync(req, true, ct);
    }

    public void ClearAuth()
    {
        EnsureSessionRestored();
        _accessToken = null;
        _csrfToken = null;
        SecureStore.SetAccessToken(null);
        ClearRefreshCookie();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _http.Dispose();
        _refreshLock.Dispose();
    }
}
