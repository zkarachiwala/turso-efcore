using System.Net.Http.Json;
using System.Text.Json;

namespace Turso.Data.Hrana;

/// <summary>
/// Thin wrapper around Turso's /v2/pipeline HTTP endpoint. Owns the HttpClient,
/// auth header, and baton (server-side stream/session token) bookkeeping.
/// One instance == one logical "connection" from the caller's point of view.
/// </summary>
internal sealed class HranaPipelineClient : IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;
    private string? _baton;
    private Uri _pipelineUri;
    private bool _disposed;

    public HranaPipelineClient(Uri databaseBaseUrl, string authToken, HttpMessageHandler? handler = null)
    {
        _http = handler is null ? new HttpClient() : new HttpClient(handler, disposeHandler: true);
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authToken);

        // libsql:// and https:// are equivalent; normalize to https here.
        var builder = new UriBuilder(databaseBaseUrl) { Scheme = "https", Port = -1 };
        _pipelineUri = new Uri(builder.Uri, "v2/pipeline");
    }

    /// <summary>
    /// Executes a single SQL statement with positional parameters and returns
    /// the raw result set. Opens/continues the server-side stream via baton.
    /// </summary>
    public async Task<StmtResult> ExecuteAsync(
        string sql,
        IReadOnlyList<object?>? parameters,
        CancellationToken cancellationToken)
    {
        var stmt = new HranaStmt
        {
            Sql = sql,
            Args = parameters?.Select(HranaValue.From).ToList()
        };

        var request = new PipelineRequest
        {
            Baton = _baton,
            Requests = new List<StreamRequest>
            {
                new() { Type = "execute", Stmt = stmt }
            }
        };

        using var response = await _http.PostAsJsonAsync(_pipelineUri, request, JsonOptions, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            // Confirmed against a live server: an invalid/expired auth token returns
            // HTTP 400 (not 401), body {"error":"JWT error: ..."}.
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            throw new TursoException(
                $"Turso pipeline request failed with HTTP {(int)response.StatusCode}: {body}");
        }

        var payload = await response.Content
            .ReadFromJsonAsync<PipelineResponse>(JsonOptions, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new TursoException("Turso returned an empty pipeline response.");

        // Server may hand back a new baton and/or redirect base_url for sticky sessions.
        _baton = payload.Baton;
        if (!string.IsNullOrEmpty(payload.BaseUrl))
        {
            _pipelineUri = new Uri(new Uri(payload.BaseUrl), "v2/pipeline");
        }

        var result = payload.Results.FirstOrDefault()
            ?? throw new TursoException("Turso pipeline response contained no results.");

        if (result.Type == "error")
        {
            // Confirmed against a live server: bad SQL -> "SQL_PARSE_ERROR",
            // UNIQUE constraint violation -> "SQLITE_CONSTRAINT".
            var err = result.Error;
            throw new TursoException($"Turso query error: {err?.Message ?? "unknown error"}", err?.Code);
        }

        return result.Response?.Result
            ?? throw new TursoException("Turso pipeline response was missing a statement result.");
    }

    /// <summary>Explicitly closes the server-side stream (best-effort).</summary>
    public async Task CloseAsync(CancellationToken cancellationToken)
    {
        if (_baton is null) return;

        var request = new PipelineRequest
        {
            Baton = _baton,
            Requests = new List<StreamRequest> { new() { Type = "close" } }
        };

        try
        {
            using var response = await _http.PostAsJsonAsync(_pipelineUri, request, JsonOptions, cancellationToken)
                .ConfigureAwait(false);
        }
        catch
        {
            // Best-effort: the server will time the stream out on its own if this fails.
        }
        finally
        {
            _baton = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        await CloseAsync(CancellationToken.None).ConfigureAwait(false);
        _http.Dispose();
    }
}
