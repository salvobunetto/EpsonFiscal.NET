using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EpsonFiscal.Abstractions;

namespace EpsonFiscal.Epos;

public sealed class EpsonFiscalClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly Uri _endpoint;
    private bool _disposed;

    public string Ip { get; }
    public int Port { get; }
    public int TimeoutSeconds { get; }
    public int FpmateTimeoutMs { get; }

    public EpsonFiscalClient(
        string ip,
        int port = 80,
        int timeoutSeconds = 10,
        int fpmateTimeoutMs = 500)
    {
        if (string.IsNullOrWhiteSpace(ip))
            throw new ArgumentException("IP is required.", nameof(ip));

        if (port <= 0 || port > 65535)
            throw new ArgumentOutOfRangeException(nameof(port), "Port must be 1..65535.");

        if (timeoutSeconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(timeoutSeconds), "Timeout must be > 0.");

        if (fpmateTimeoutMs <= 0)
            throw new ArgumentOutOfRangeException(nameof(fpmateTimeoutMs), "FPMate timeout must be > 0.");

        Ip = ip.Trim();
        Port = port;
        TimeoutSeconds = timeoutSeconds;
        FpmateTimeoutMs = fpmateTimeoutMs;

        _endpoint = new EpsonEndpoint(Ip, Port).BuildFpmateUri(timeoutMs: FpmateTimeoutMs);

        _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(TimeoutSeconds)
        };
    }

    public async Task<EpsonFiscalResult> SendAsync(string xml, CancellationToken ct = default)
    {
        EnsureNotDisposed();

        if (string.IsNullOrWhiteSpace(xml))
            throw new ArgumentException("XML is required.", nameof(xml));

        var responseXml = await PostAsync(xml, ct).ConfigureAwait(false);
        return EpsonFiscalApi.ParseResponse(responseXml);
    }

    public Task<string> SendRawAsync(string xml, CancellationToken ct = default)
    {
        EnsureNotDisposed();

        if (string.IsNullOrWhiteSpace(xml))
            throw new ArgumentException("XML is required.", nameof(xml));

        return PostAsync(xml, ct);
    }

    private async Task<string> PostAsync(string soapXml, CancellationToken ct)
    {
        using var content = new StringContent(soapXml, Encoding.UTF8, "text/xml");
        content.Headers.ContentType = new MediaTypeHeaderValue("text/xml") { CharSet = "utf-8" };

        using var resp = await _http.PostAsync(_endpoint, content, ct).ConfigureAwait(false);

        // Errori HTTP più chiari (es. 404/500) invece di fallire “dopo” nel parsing
        resp.EnsureSuccessStatusCode();

        return await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(EpsonFiscalClient));
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _http.Dispose();
    }
}
